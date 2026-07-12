using FluentValidation;

namespace Core.Application.DTOs.Identity.User.Validators
{
    public class UpdateUserDTOValidator :AbstractValidator<UpdateUserDTO>
    {
        public UpdateUserDTOValidator() 
        {
            Include(new BaseUserDTOValidator());
        }
    }
}
