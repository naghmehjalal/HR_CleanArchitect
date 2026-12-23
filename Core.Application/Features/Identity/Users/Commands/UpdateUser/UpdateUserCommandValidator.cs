using Core.Application.Common.Validation;
using static Core.Domain.Common.Constants;

namespace Core.Application.Features.Identity.Users.Commands.UpdateUser;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.UpdateUserDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdateUserDTO.Id).RequiredGuid();
                RuleFor(x => x.UpdateUserDTO.FirstName).MaximumLength(NameConsts.MaxLength);
                RuleFor(x => x.UpdateUserDTO.LastName).MaximumLength(NameConsts.MaxLength);
                RuleFor(x => x.UpdateUserDTO.Gender).IsInEnum();
            });
    }
}