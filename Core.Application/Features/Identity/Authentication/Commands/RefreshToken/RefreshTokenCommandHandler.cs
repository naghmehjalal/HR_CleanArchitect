using Core.Application.DTOs.Identity.Authentication;
using Core.Application.IServices.SecurityManager;
namespace Core.Application.Features.Identity.Authentication.Commands.RefreshToken;

public class RefreshTokenCommandHandler(IAuthenticationService service)
    : IRequestHandler<RefreshTokenCommand, Result<TokenResponseDTO>>
{
    public Task<Result<TokenResponseDTO>> Handle(RefreshTokenCommand request, CancellationToken ct)
        => service.Refresh(request.RefreshTokenRequestDTO, ct);
}