using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Authentication.Commands.ConfirmEmail;

public class ConfirmEmailCommandHandler(IAuthenticationService service)
    : IRequestHandler<ConfirmEmailCommand, Result>
{
    public Task<Result> Handle(ConfirmEmailCommand request, CancellationToken ct)
        => service.ConfirmEmail(request.ConfirmEmailDTO, ct);
}