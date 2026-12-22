using Core.Application.DTOs.Identity.Authentication;

namespace Core.Application.Features.Identity.Authentication.Commands.ConfirmEmail;

public class ConfirmEmailCommand : IRequest<Result>
{
    public ConfirmEmailDTO ConfirmEmailDTO { get; set; } = null!;
}