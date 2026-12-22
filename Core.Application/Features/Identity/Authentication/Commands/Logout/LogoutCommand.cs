using Core.Application.DTOs.Identity.Authentication;

namespace Core.Application.Features.Identity.Authentication.Commands.Logout;

public class LogoutCommand : IRequest<Result>
{
    public RefreshTokenRequestDTO RefreshTokenRequestDTO { get; set; } = null!;
}