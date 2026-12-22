// Features/Identity/Authentication/Commands/Register/RegisterCommand.cs
using Core.Application.DTOs.Identity.Authentication;

namespace Core.Application.Features.Identity.Authentication.Commands.Register;

public class RegisterCommand : IRequest<Result>
{
    public RegisterDTO RegisterDTO { get; set; } = null!;
}