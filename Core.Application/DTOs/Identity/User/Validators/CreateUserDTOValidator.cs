using FluentValidation;

namespace Core.Application.DTOs.Identity.User.Validators
{
    public class CreateUserDTOValidator: AbstractValidator<CreateUserDTO>
    {
        public CreateUserDTOValidator()
        {
            Include(new BaseUserDTOValidator());
        }
    }
}
