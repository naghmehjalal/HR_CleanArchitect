using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.CreateEmployeeEducation;
public class CreateEmployeeEducationCommandValidator :AbstractValidator<CreateEmployeeEducationCommand>
{
    public CreateEmployeeEducationCommandValidator()
    {
        RuleFor(x => x.CreateEmployeeEducationDTO)
                .NotNull().WithMessage(ValidationMessages.Required)
                .DependentRules(() =>
                {
                    RuleFor(x => x.CreateEmployeeEducationDTO.EmployeeId).NotEmpty();
                    RuleFor(x => x.CreateEmployeeEducationDTO.DegreeId).NotEmpty();
                    RuleFor(x => x.CreateEmployeeEducationDTO.EducationId).NotEmpty();
                    RuleFor(x => x.CreateEmployeeEducationDTO.StartDate).NotEmpty();

                    RuleFor(x => x.CreateEmployeeEducationDTO.EndDate)
                        .GreaterThanOrEqualTo(x => x.CreateEmployeeEducationDTO.StartDate)
                        .When(x => x.CreateEmployeeEducationDTO.EndDate.HasValue)
                        .WithMessage("End date cannot be before start date.");
                });
    }
}
