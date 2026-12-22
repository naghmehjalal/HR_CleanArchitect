using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Authentication.Commands.Logout;

public class LogoutCommandHandler(IAuthenticationService service)
    : IRequestHandler<LogoutCommand, Result>
{
    public Task<Result> Handle(LogoutCommand request, CancellationToken ct)
        => service.Logout(request.RefreshTokenRequestDTO, ct);
}