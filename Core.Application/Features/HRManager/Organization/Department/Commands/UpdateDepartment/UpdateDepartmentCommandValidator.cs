using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Organization.Department.Commands.UpdateDepartment;
public class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
        RuleFor(x => x.UpdateDepartmentDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdateDepartmentDTO.Name)
                    .RequiredString()
                    .NameRules();
            });
    }
}