using Core.Application.Common.Validation;
using FluentValidation;
namespace Core.Application.Features.HRManager.Organization.Department.Commands.UpdateDepartment;

public class UpdateDepartmentCommandValidator :AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(x => x.UpdateDepartmentDTO.Id)
            .RequiredGuid();
        RuleFor(x => x.UpdateDepartmentDTO.Name)
            .NameRules();
    }
}
