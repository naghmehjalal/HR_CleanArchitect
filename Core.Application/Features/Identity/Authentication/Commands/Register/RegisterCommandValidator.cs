// RegisterCommandValidator.cs
using Core.Application.Common.Validation;

namespace Core.Application.Features.Identity.Authentication.Commands.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.RegisterDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.RegisterDTO.UserName)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required)
                    .Length(3, 50).WithMessage(ValidationMessages.BetweenLength)
                    .Must(u => !u.Contains('@')).WithMessage(ValidationMessages.UserNameCannotContainAt);

                RuleFor(x => x.RegisterDTO.Email)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required)
                    .MaximumLength(256).WithMessage(ValidationMessages.MaxLength)
                    .EmailAddress().WithMessage(ValidationMessages.InvalidEmail);

                RuleFor(x => x.RegisterDTO.Password)
                    .NotEmpty().WithMessage(ValidationMessages.Required);

                RuleFor(x => x.RegisterDTO.ConfirmPassword)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required)
                    .Equal(x => x.RegisterDTO.Password)
                    .WithMessage(ValidationMessages.PasswordMismatch);
            });
    }
}