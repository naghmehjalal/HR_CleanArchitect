using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.UpdateDepartment;

public class UpdateDepartmentCommandValidator :AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(x => x.UpdateDepartmentDTO)
           .NotNull()
           .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.UpdateDepartmentDTO.Id)
            .RequiredGuid();

        RuleFor(x => x.UpdateDepartmentDTO.Name)
            .NameRules();
    }
}
