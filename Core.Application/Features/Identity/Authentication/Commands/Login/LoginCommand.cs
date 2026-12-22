// Features/Identity/Authentication/Commands/Login/LoginCommand.cs
using Core.Application.DTOs.Identity.Authentication;
using Core.Application.DTOs.Identity.User;

namespace Core.Application.Features.Identity.Authentication.Commands.Login;

public class LoginCommand : IRequest<Result<TokenResponseDTO>>
{
    public LoginDTO LoginDTO { get; set; } = null!;
}