// RegisterCommandHandler.cs
using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Authentication.Commands.Register;

public class RegisterCommandHandler(IAuthenticationService authenticationService)
    : IRequestHandler<RegisterCommand, Result>
{
    public Task<Result> Handle(
        RegisterCommand request, CancellationToken cancellationToken)
        => authenticationService.Register(request.RegisterDTO, cancellationToken);
}