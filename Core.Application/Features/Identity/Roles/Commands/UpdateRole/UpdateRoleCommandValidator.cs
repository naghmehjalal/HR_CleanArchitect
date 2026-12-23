using Core.Application.Common.Validation;

namespace Core.Application.Features.Identity.Roles.Commands.UpdateRole;

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(x => x.UpdateRoleDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdateRoleDTO.RoleId).RequiredGuid();
                RuleFor(x => x.UpdateRoleDTO.Name).NameRules();
            });
    }
}