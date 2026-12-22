using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Authentication.Commands.ResendConfirmationEmail;

public class ResendConfirmationEmailCommandHandler(IAuthenticationService authenticationService)
    : IRequestHandler<ResendConfirmationEmailCommand, Result>
{
    public Task<Result> Handle(
        ResendConfirmationEmailCommand request, CancellationToken cancellationToken)
        => authenticationService.ResendConfirmationEmail(
            request.ResendConfirmationEmailDTO, cancellationToken);
}