using Core.Application.DTOs.Identity.Authentication;

namespace Core.Application.Features.Identity.Authentication.Commands.ResendConfirmationEmail;

public class ResendConfirmationEmailCommand : IRequest<Result>
{
    public ResendConfirmationEmailDTO ResendConfirmationEmailDTO { get; set; } = null!;
}