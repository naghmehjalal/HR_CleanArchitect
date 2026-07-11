using FluentValidation;

namespace Core.Application.DTOs.Identity.User.Validators;

public class RegisterValidator :AbstractValidator<RegisterDTO>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Email)
               .NotEmpty()
               .EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .Equal(p => p.Password);
        RuleFor(x => x.UserName).NotEmpty();
    }
}
