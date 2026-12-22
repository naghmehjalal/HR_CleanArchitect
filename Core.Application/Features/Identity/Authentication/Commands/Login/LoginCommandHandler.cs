// LoginCommandHandler.cs
using Core.Application.Contracts;
using Core.Application.DTOs.Identity.Authentication;
using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Authentication.Commands.Login;

public class LoginCommandHandler(IAuthenticationService authenticationService)
    : IRequestHandler<LoginCommand, Result<TokenResponseDTO>>
{
    public Task<Result<TokenResponseDTO>> Handle(
        LoginCommand request, CancellationToken cancellationToken)
        => authenticationService.Login(request.LoginDTO, cancellationToken);
}