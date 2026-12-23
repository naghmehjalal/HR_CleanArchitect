using Core.Application.Common.Validation;

namespace Core.Application.Features.Identity.Roles.Commands.CreateRole;

public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(x => x.CreateRoleDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.CreateRoleDTO.Name).NameRules();
            });
    }
}           