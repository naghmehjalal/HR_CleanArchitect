using Core.Application.Common.Validation;

namespace Core.Application.Features.Identity.UserRoles.Commands.AssignRoles;

public class AssignRolesCommandValidator : AbstractValidator<AssignRolesCommand>
{
    public AssignRolesCommandValidator()
    {
        RuleFor(x => x.AssignRolesDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.AssignRolesDTO.UserId).RequiredGuid();
                RuleFor(x => x.AssignRolesDTO.RoleIds)
                    .NotEmpty().WithMessage(ValidationMessages.Required);
            });
    }
}