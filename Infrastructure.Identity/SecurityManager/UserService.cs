using System.Linq.Expressions;
using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.User;
using Core.Application.IServices.SecurityManager;
using Infrastructure.Identity.AspNetIdentity;
using Infrastructure.Identity.Constant;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Identity.SecurityManager;

public class UserService(UserManager<ApplicationUser> userManager,
                         ILogger<UserService> logger,
                         ITokenService tokenService) : IUserService
{
    // One projection used by both queries and single-entity mapping
    private static readonly Expression<Func<ApplicationUser, UserDTO>> Projection = u => new UserDTO
    {
        UserId = u.Id,
        UserName = u.UserName!,
        Email = u.Email!,
        FirstName = u.FirstName,
        LastName = u.LastName,
        Gender = u.Gender,
        EmailConfirmed = u.EmailConfirmed,
        IsBlocked = u.IsBlocked,
        IsDeleted = u.IsDeleted
    };

    private static readonly Func<ApplicationUser, UserDTO> ToDto = Projection.Compile();

    // Goes through the global !IsDeleted filter (unlike FindByIdAsync)
    private Task<ApplicationUser?> FindActiveAsync(Guid id, CancellationToken ct)
        => userManager.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<Result<UserDTO>> CreateUser(CreateUserDTO dto, CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = new ApplicationUser(dto.Email, dto.UserName, dto.FirstName, dto.LastName);
            //var result = await userManager.CreateAsync(user, dto.Password);

            //return result.Succeeded
            //    ? Result<UserDTO>.Success(ToDto(user))
            //    : result.ToFailure<UserDTO>("User.CreateUser");

            user.EmailConfirmed = true;   // created by an admin

            var result = await userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return result.ToFailure<UserDTO>("User.CreateUser");

            var addRole = await userManager.AddToRoleAsync(user, RoleNames.User);
            if (!addRole.Succeeded)
            {
                await userManager.DeleteAsync(user);
                return addRole.ToFailure<UserDTO>("User.CreateUser");
            }

            return Result<UserDTO>.Success(ToDto(user));

        }
        catch (OperationCanceledException)
        {
            return Result<UserDTO>.Failure(Error.Cancelled("User.CreateUser", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while creating user {UserName}", dto.UserName);
            return Result<UserDTO>.Failure(Error.Unexpected("User.CreateUser", IdentityMessages.Common.Unexpected));
        }
    }

    public async Task<Result<UserDTO>> UpdateUser(UpdateUserDTO dto, CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await FindActiveAsync(dto.Id, cancellationToken);
            if (user is null)
                return Result<UserDTO>.Failure(Error.NotFound("User.UpdateUser", IdentityMessages.User.NotFound));

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Gender = dto.Gender;

            var result = await userManager.UpdateAsync(user);

            return result.Succeeded
                ? Result<UserDTO>.Success(ToDto(user))
                : result.ToFailure<UserDTO>("User.UpdateUser");
        }
        catch (OperationCanceledException)
        {
            return Result<UserDTO>.Failure(Error.Cancelled("User.UpdateUser", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while updating user {UserId}", dto.Id);
            return Result<UserDTO>.Failure(Error.Unexpected("User.UpdateUser", IdentityMessages.Common.Unexpected));
        }
    }

    public async Task<Result> SoftDeleteUser(Guid userId, CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await FindActiveAsync(userId, cancellationToken);
            if (user is null)
                return Result.Failure(Error.NotFound("User.SoftDeleteUser", IdentityMessages.User.NotFound));

            // The last active admin must not be deleted
            if (await userManager.IsInRoleAsync(user, RoleNames.Admin))
            {
                var admins = await userManager.GetUsersInRoleAsync(RoleNames.Admin);
                if (admins.Count <= 1)
                    return Result.Failure(Error.Validation("User.SoftDeleteUser", IdentityMessages.User.CannotDeleteLastAdmin));
            }

            user.IsDeleted = true;
            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return result.ToFailure("User.SoftDeleteUser");

            // Invalidate existing tokens/sessions of the deleted user
            await userManager.UpdateSecurityStampAsync(user);
            await tokenService.RevokeAllForUserAsync(user.Id, cancellationToken);

            return Result.Success(true);
        }
        catch (OperationCanceledException)
        {
            return Result.Failure(Error.Cancelled("User.SoftDeleteUser", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while deleting user {UserId}", userId);
            return Result.Failure(Error.Unexpected("User.SoftDeleteUser", IdentityMessages.Common.Unexpected));
        }
    }

    // The global !IsDeleted filter already applies here
    public Task<List<UserDTO>> GetActiveUsers(CancellationToken cancellationToken = default)
        => userManager.Users
            .AsNoTracking()
            .Select(Projection)
            .ToListAsync(cancellationToken);

    public Task<List<UserDTO>> GetAllUsers(CancellationToken cancellationToken = default)
        => userManager.Users
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Select(Projection)
            .ToListAsync(cancellationToken);

    public Task<bool> EmailExists(string email, CancellationToken cancellationToken = default)
    {
        var normalized = userManager.NormalizeEmail(email);
        return userManager.Users.AnyAsync(u => u.NormalizedEmail == normalized, cancellationToken);
    }

    public Task<bool> UserNameExists(string userName, CancellationToken cancellationToken = default)
    {
        var normalized = userManager.NormalizeName(userName);
        return userManager.Users.AnyAsync(u => u.NormalizedUserName == normalized, cancellationToken);
    }

    public async Task<Result<UserDTO>> GetUserById(
      Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.Users     
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(Projection)
            .FirstOrDefaultAsync(cancellationToken);

        return user is null
            ? Result<UserDTO>.Failure(
                Error.NotFound("User.GetUserById", IdentityMessages.User.NotFound))
            : Result<UserDTO>.Success(user);    
    }

 
}