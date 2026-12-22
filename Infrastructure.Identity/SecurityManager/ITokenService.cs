using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.Authentication;
using Infrastructure.Identity.AspNetIdentity;
namespace Infrastructure.Identity.SecurityManager;

public interface ITokenService
{
    Task<TokenResponseDTO> IssueAsync(ApplicationUser user, CancellationToken ct);
    Task<Result<TokenResponseDTO>> RefreshAsync(string refreshToken, CancellationToken ct);
    Task RevokeAsync(string refreshToken, CancellationToken ct);
    Task RevokeAllForUserAsync(Guid userId, CancellationToken ct);
}