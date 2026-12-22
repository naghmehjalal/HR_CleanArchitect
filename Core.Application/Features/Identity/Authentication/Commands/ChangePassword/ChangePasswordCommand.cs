using Core.Application.DTOs.Identity.Authentication;

namespace Core.Application.Features.Identity.Authentication.Commands.ChangePassword;

public class ChangePasswordCommand : IRequest<Result>
{
    public ChangePasswordDTO ChangePasswordDTO { get; set; } = null!;
}