using Core.Application.DTOs.Identity.User;
using FluentValidation;

namespace Core.Application.DTOs.Identity.User.Validators
{
    public class BaseUserDTOValidator : AbstractValidator<BaseUserDTO>
    {
        public BaseUserDTOValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();
            RuleFor(x => x.Password).NotEmpty();
            RuleFor(x => x.UserName).NotEmpty();
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.LastName).NotEmpty();
        }
    }
}
