using Core.Application.DTOs.Identity.Authentication;
using Core.Application.DTOs.Identity.User;
namespace Core.Application.IServices.SecurityManager;

public interface IAuthenticationService
{
    Task<Result> Register(RegisterDTO dto, CancellationToken ct);
    Task<Result> ConfirmEmail(ConfirmEmailDTO dto, CancellationToken ct);
    Task<Result> Logout(RefreshTokenRequestDTO dto, CancellationToken ct);
    Task<Result> ChangePassword(ChangePasswordDTO dto, CancellationToken ct);
    Task<Result<TokenResponseDTO>> Login(LoginDTO dto, CancellationToken ct);
    Task<Result<TokenResponseDTO>> Refresh(RefreshTokenRequestDTO dto, CancellationToken ct);
    Task<Result> ResendConfirmationEmail(ResendConfirmationEmailDTO dto, CancellationToken ct);
}