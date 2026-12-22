using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Authentication.Commands.ChangePassword;

public class ChangePasswordCommandHandler(IAuthenticationService service)
    : IRequestHandler<ChangePasswordCommand, Result>
{
    public Task<Result> Handle(ChangePasswordCommand request, CancellationToken ct)
        => service.ChangePassword(request.ChangePasswordDTO, ct);
}