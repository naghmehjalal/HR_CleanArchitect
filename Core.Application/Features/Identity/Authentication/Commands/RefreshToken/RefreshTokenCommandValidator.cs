using Core.Application.Common.Validation;

namespace Core.Application.Features.Identity.Authentication.Commands.RefreshToken;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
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