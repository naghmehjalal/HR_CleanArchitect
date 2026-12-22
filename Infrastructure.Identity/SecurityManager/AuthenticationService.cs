using System.Net;
using System.Text;
using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.Authentication;
using Core.Application.DTOs.Identity.User;
using Core.Application.IServices.EmailManager;
using Core.Application.IServices.SecurityManager;
using Infrastructure.Identity.AspNetIdentity;
using Infrastructure.Identity.Constant;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Identity.SecurityManager;

public class AuthenticationService(UserManager<ApplicationUser> userManager,
                                   SignInManager<ApplicationUser> signInManager,
                                   ITokenService tokenService,
                                   ICurrentUserService currentUser,
                                   IEmailService emailService,
                                   IConfiguration configuration,
                                   ILogger<AuthenticationService> logger) : IAuthenticationService
{
    public async Task<Result> Register(RegisterDTO dto, CancellationToken ct)
    {
        try
        {
            ct.ThrowIfCancellationRequested();

            var user = new ApplicationUser(dto.Email, dto.UserName, null, null);
            var create = await userManager.CreateAsync(user, dto.Password);
            if (!create.Succeeded)
                return create.ToFailure("Auth.Register");

            // Self-registered users only ever get the User role
            var addRole = await userManager.AddToRoleAsync(user, RoleNames.User);
            if (!addRole.Succeeded)
            {
                logger.LogError("Could not assign role to new user {UserId}", user.Id);
                await userManager.DeleteAsync(user);
                return Result.Failure(Error.Unexpected("Auth.Register", IdentityMessages.Common.Unexpected));
            }

            try
            {
                await SendConfirmationEmailAsync(user, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Confirmation email failed for user {UserId}", user.Id);
                return Result.Failure(Error.Unexpected("Auth.Register", IdentityMessages.Auth.EmailSendFailed));
            }

            return Result.Success(true);
        }
        catch (OperationCanceledException)
        {
            return Result.Failure(Error.Cancelled("Auth.Register", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while registering {UserName}", dto.UserName);
            return Result.Failure(Error.Unexpected("Auth.Register", IdentityMessages.Common.Unexpected));
        }
    }

    public async Task<Result> ConfirmEmail(ConfirmEmailDTO dto, CancellationToken ct)
    {
        try
        {
            ct.ThrowIfCancellationRequested();

            var invalid = Result.Failure(
                Error.Validation("Auth.ConfirmEmail", IdentityMessages.Auth.InvalidConfirmationLink));

            var user = await userManager.Users.FirstOrDefaultAsync(u => u.Id == dto.UserId, ct);
            if (user is null) return invalid;

            string token;
            try { token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(dto.Token)); }
            catch (FormatException) { return invalid; }

            var result = await userManager.ConfirmEmailAsync(user, token);
            return result.Succeeded ? Result.Success() : invalid;
        }
        catch (OperationCanceledException)
        {
            return Result.Failure(Error.Cancelled("Auth.ConfirmEmail", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while confirming email for {UserId}", dto.UserId);
            return Result.Failure(Error.Unexpected("Auth.ConfirmEmail", IdentityMessages.Common.Unexpected));
        }
    }

    public async Task<Result<TokenResponseDTO>> Login(LoginDTO dto, CancellationToken ct)
    {
        try
        {
            ct.ThrowIfCancellationRequested();

            var invalid = Result<TokenResponseDTO>.Failure(
                Error.Unauthorized("Auth.Login", IdentityMessages.Auth.InvalidCredentials));

            var user = dto.Identifier.Contains('@')
                ? await userManager.FindByEmailAsync(dto.Identifier)
                : await userManager.FindByNameAsync(dto.Identifier);
            if (user is null) return invalid;

            // Checks lockout, confirmed email and password (no cookie is created)
            var result = await signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);

            if (result.IsLockedOut)
                return Result<TokenResponseDTO>.Failure(Error.Unauthorized("Auth.Login", IdentityMessages.Auth.LockedOut));
            if (result.IsNotAllowed)
                return Result<TokenResponseDTO>.Failure(Error.Unauthorized("Auth.Login", IdentityMessages.Auth.EmailNotConfirmed));
            if (!result.Succeeded) return invalid;

            // SignInManager does not look at IsBlocked
            if (user.IsBlocked)
                return Result<TokenResponseDTO>.Failure(Error.Unauthorized("Auth.Login", IdentityMessages.Auth.Blocked));

            return Result<TokenResponseDTO>.Success(await tokenService.IssueAsync(user, ct));
        }
        catch (OperationCanceledException)
        {
            return Result<TokenResponseDTO>.Failure(Error.Cancelled("Auth.Login", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error during login");
            return Result<TokenResponseDTO>.Failure(Error.Unexpected("Auth.Login", IdentityMessages.Common.Unexpected));
        }
    }

    public async Task<Result<TokenResponseDTO>> Refresh(RefreshTokenRequestDTO dto, CancellationToken ct)
    {
        try
        {
            return await tokenService.RefreshAsync(dto.RefreshToken, ct);
        }
        catch (OperationCanceledException)
        {
            return Result<TokenResponseDTO>.Failure(Error.Cancelled("Auth.Refresh", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error during token refresh");
            return Result<TokenResponseDTO>.Failure(Error.Unexpected("Auth.Refresh", IdentityMessages.Common.Unexpected));
        }
    }

    public async Task<Result> Logout(RefreshTokenRequestDTO dto, CancellationToken ct)
    {
        try
        {
            await tokenService.RevokeAsync(dto.RefreshToken, ct);
            return Result.Success();
        }
        catch (OperationCanceledException)
        {
            return Result.Failure(Error.Cancelled("Auth.Logout", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error during logout");
            return Result.Failure(Error.Unexpected("Auth.Logout", IdentityMessages.Common.Unexpected));
        }
    }

    public async Task<Result> ChangePassword(ChangePasswordDTO dto, CancellationToken ct)
    {
        try
        {
            ct.ThrowIfCancellationRequested();

            if (currentUser.UserId is not { } userId)
                return Result.Failure(Error.Unauthorized("Auth.ChangePassword", IdentityMessages.Auth.NotAuthenticated));

            var user = await userManager.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
            if (user is null)
                return Result.Failure(Error.NotFound("Auth.ChangePassword", IdentityMessages.User.NotFound));

            var result = await userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                return result.ToFailure<bool>("Auth.ChangePassword");

            // All other sessions must log in again
            await tokenService.RevokeAllForUserAsync(user.Id, ct);
            return Result.Success();
        }
        catch (OperationCanceledException)
        {
            return Result.Failure(Error.Cancelled("Auth.ChangePassword", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while changing password");
            return Result.Failure(Error.Unexpected("Auth.ChangePassword", IdentityMessages.Common.Unexpected));
        }
    }

    private async Task SendConfirmationEmailAsync(ApplicationUser user, CancellationToken ct)
    {
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var encoded = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        var baseUrl = configuration["App:EmailConfirmationUrl"]
            ?? throw new InvalidOperationException("App:EmailConfirmationUrl is not configured.");

        var link = QueryHelpers.AddQueryString(baseUrl, new Dictionary<string, string?>
        {
            ["userId"] = user.Id.ToString(),
            ["token"] = encoded
        });

        // User-controlled values must be encoded inside HTML
        var body = $"""
            <div dir="rtl" style="font-family:Tahoma,sans-serif">
              <p>سلام {WebUtility.HtmlEncode(user.UserName)}،</p>
              <p>برای تأیید ایمیل خود روی لینک زیر کلیک کنید:</p>
              <p><a href="{WebUtility.HtmlEncode(link)}">تأیید ایمیل</a></p>
            </div>
            """;

        await emailService.SendEmailAsync(user.Email!, "تأیید ایمیل", body, ct);
    }

    public async Task<Result> ResendConfirmationEmail(ResendConfirmationEmailDTO dto, CancellationToken ct)
    {
        try
        {
            ct.ThrowIfCancellationRequested();

            var user = await userManager.FindByEmailAsync(dto.Email);

            // Same response for unknown, blocked or already confirmed accounts
            if (user is null || user.IsBlocked || user.EmailConfirmed)
                return Result.Success();

            await SendConfirmationEmailAsync(user, ct);
            return Result.Success();
        }
        catch (OperationCanceledException)
        {
            return Result.Failure(Error.Cancelled("Auth.ResendConfirmation", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            // Logged only: an error response would reveal that the account exists
            logger.LogError(ex, "Resending the confirmation email failed");
            return Result.Success();
        }
    }
}