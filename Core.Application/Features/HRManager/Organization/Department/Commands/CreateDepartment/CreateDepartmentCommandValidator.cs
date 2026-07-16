using Core.Application.Common.Validation;
using FluentValidation;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.CreateDepartment;

public class CreateDepartmentCommandValidator :AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentCommandValidator()
    {
        RuleFor(x => x.CreateDepartmentDTO)
            .NotNull()
            .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.CreateDepartmentDTO.Name)
                .NameRules();
    }
}
