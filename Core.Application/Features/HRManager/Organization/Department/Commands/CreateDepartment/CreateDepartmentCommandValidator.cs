using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.CreateDepartment;

public class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentCommandValidator()
    {
        RuleFor(x => x.CreateDepartmentDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.CreateDepartmentDTO.Name)
                    .RequiredString()
                    .NameRules();
            });
    }
}