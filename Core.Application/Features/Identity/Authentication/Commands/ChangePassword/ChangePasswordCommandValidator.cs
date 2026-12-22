using Core.Application.Common.Validation;

namespace Core.Application.Features.Identity.Authentication.Commands.ChangePassword;

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.ChangePasswordDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.ChangePasswordDTO.CurrentPassword)
                    .NotEmpty().WithMessage(ValidationMessages.Required);

                RuleFor(x => x.ChangePasswordDTO.NewPassword)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required)
                    .NotEqual(x => x.ChangePasswordDTO.CurrentPassword)
                    .WithMessage(ValidationMessages.NewPasswordCannotBeSameAsCurrent);

                RuleFor(x => x.ChangePasswordDTO.ConfirmPassword)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required)
                    .Equal(x => x.ChangePasswordDTO.NewPassword)
                    .WithMessage(ValidationMessages.PasswordMismatch);
            });
    }
}