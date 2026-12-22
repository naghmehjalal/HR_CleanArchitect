using Core.Application.DTOs.Identity.Authentication;

namespace Core.Application.Features.Identity.Authentication.Commands.RefreshToken;

public class RefreshTokenCommand : IRequest<Result<TokenResponseDTO>>
{
    public RefreshTokenRequestDTO RefreshTokenRequestDTO { get; set; } = null!;
}