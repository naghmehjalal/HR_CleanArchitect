using Core.Application.Common.Validation;

namespace Core.Application.Features.Identity.Authentication.Commands.Logout;

public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(x => x.RefreshTokenRequestDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.RefreshTokenRequestDTO.RefreshToken)
                    .NotEmpty().WithMessage(ValidationMessages.Required);
            });
    }
}