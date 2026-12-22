// LoginCommandValidator.cs
using Core.Application.Common.Validation;

namespace Core.Application.Features.Identity.Authentication.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.LoginDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.LoginDTO.Identifier)
                    .NotEmpty().WithMessage(ValidationMessages.Required)
                    .MaximumLength(256).WithMessage(ValidationMessages.MaxLength);

                RuleFor(x => x.LoginDTO.Password)
                    .NotEmpty().WithMessage(ValidationMessages.Required);
            });
    }
}