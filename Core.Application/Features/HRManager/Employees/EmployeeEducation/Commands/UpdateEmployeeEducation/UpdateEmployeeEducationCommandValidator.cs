using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.UpdateEmployeeEducation;

public class UpdateEmployeeEducationCommandValidator : AbstractValidator<UpdateEmployeeEducationCommand>
{
    public UpdateEmployeeEducationCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
        RuleFor(x => x.UpdateEmployeeEducationDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdateEmployeeEducationDTO.DegreeId).RequiredGuid();

                RuleFor(x => x.UpdateEmployeeEducationDTO.EducationId).RequiredGuid();

                RuleFor(x => x.UpdateEmployeeEducationDTO.StartDate)
                    .NotEmpty().WithMessage(ValidationMessages.Required);

                RuleFor(x => x.UpdateEmployeeEducationDTO.EndDate)
                    .GreaterThan(x => x.UpdateEmployeeEducationDTO.StartDate)
                    .When(x => x.UpdateEmployeeEducationDTO.EndDate.HasValue)
                    .WithMessage(ValidationMessages.EndDateAfterStartDate);
            });
    }
}
