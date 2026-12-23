using Core.Application.Common.Validation;
using static Core.Domain.Common.Constants;

namespace Core.Application.Features.Identity.Users.Commands.CreateUser;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.CreateUserDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.CreateUserDTO.UserName).UserNameRules();

                RuleFor(x => x.CreateUserDTO.Email)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required)
                    .MaximumLength(256)
                    .EmailAddress().WithMessage(ValidationMessages.InvalidEmail);

                RuleFor(x => x.CreateUserDTO.Password)
                    .NotEmpty().WithMessage(ValidationMessages.Required);

                RuleFor(x => x.CreateUserDTO.ConfirmPassword)
                    .Equal(x => x.CreateUserDTO.Password)
                    .WithMessage(ValidationMessages.PasswordMismatch);

                RuleFor(x => x.CreateUserDTO.FirstName).MaximumLength(NameConsts.MaxLength);
                RuleFor(x => x.CreateUserDTO.LastName).MaximumLength(NameConsts.MaxLength);
            });
    }
}