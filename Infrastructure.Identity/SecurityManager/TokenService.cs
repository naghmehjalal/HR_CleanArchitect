using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.Authentication;
using Infrastructure.Identity.AspNetIdentity;
using Infrastructure.Identity.Constant;
using Infrastructure.Identity.Context;
using Infrastructure.Identity.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Identity.SecurityManager;

public class TokenService(SecurityContext db,
                          UserManager<ApplicationUser> userManager,
                          IOptions<JwtSettings> options,
                          ILogger<TokenService> logger) : ITokenService
{
    private readonly JwtSettings _jwt = options.Value;

    public async Task<TokenResponseDTO> IssueAsync(ApplicationUser user, CancellationToken ct)
    {
        var (accessToken, expires) = await CreateAccessTokenAsync(user);
        var refreshToken = await CreateRefreshTokenAsync(user.Id, ct);

        return new TokenResponseDTO
        {
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = expires,
            RefreshToken = refreshToken
        };
    }

    public async Task<Result<TokenResponseDTO>> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var hash = Hash(refreshToken);
        var stored = await db.RefreshTokens.Include(t => t.User)
                             .FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

        var invalid = Result<TokenResponseDTO>.Failure(
            Error.Unauthorized("Auth.Refresh", IdentityMessages.Auth.InvalidRefreshToken));

        if (stored is null) return invalid;

        // A revoked token being used again means it may have been stolen: kill every session
        if (stored.RevokedAtUtc is not null)
        {
            logger.LogWarning("Revoked refresh token reuse detected for user {UserId}", stored.UserId);
            await RevokeAllForUserAsync(stored.UserId, ct);
            return invalid;
        }

        if (!stored.IsActive || stored.User.IsBlocked) return invalid;

        var (access, expires) = await CreateAccessTokenAsync(stored.User);
        var newRefresh = await CreateRefreshTokenAsync(stored.UserId, ct, saveChanges: false);

        // Rotation: the old token is replaced by the new one
        stored.RevokedAtUtc = DateTimeOffset.UtcNow;
        stored.ReplacedByTokenHash = Hash(newRefresh);
        await db.SaveChangesAsync(ct);

        return Result<TokenResponseDTO>.Success(new TokenResponseDTO
        {
            AccessToken = access,
            AccessTokenExpiresAtUtc = expires,
            RefreshToken = newRefresh
        });
    }

    public async Task RevokeAsync(string refreshToken, CancellationToken ct)
    {
        var hash = Hash(refreshToken);
        var stored = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (stored is null || stored.RevokedAtUtc is not null) return;

        stored.RevokedAtUtc = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task RevokeAllForUserAsync(Guid userId, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAtUtc, now), ct);
    }

    private async Task<(string Token, DateTimeOffset Expires)> CreateAccessTokenAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var expires = DateTimeOffset.UtcNow.AddMinutes(_jwt.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = expires.UtcDateTime,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)),
                SecurityAlgorithms.HmacSha256)
        };

        return (new JsonWebTokenHandler().CreateToken(descriptor), expires);
    }

    private async Task<string> CreateRefreshTokenAsync(Guid userId, CancellationToken ct, bool saveChanges = true)
    {
        var raw = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));

        db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = Hash(raw),
            CreatedAtUtc = DateTimeOffset.UtcNow,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddDays(_jwt.RefreshTokenDays)
        });

        if (saveChanges) await db.SaveChangesAsync(ct);
        return raw;
    }

    // Only the hash is stored in the database
    private static string Hash(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}