using Core.Application.Common.Validation;
using FluentValidation;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.DeleteDepartment;

public class DeleteDepartmentCommandValidator :AbstractValidator<DeleteDepartmentCommand>
{
    public DeleteDepartmentCommandValidator()
    {
        RuleFor(x => x.Id)
            .RequiredGuid();
    }

}
