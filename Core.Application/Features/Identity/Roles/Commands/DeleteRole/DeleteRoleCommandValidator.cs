using Core.Application.Common.Validation;
namespace Core.Application.Features.Identity.Roles.Commands.DeleteRole;

public class DeleteRoleCommandValidator : AbstractValidator<DeleteRoleCommand>
{
    public DeleteRoleCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
    }
}