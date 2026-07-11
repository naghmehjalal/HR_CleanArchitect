using Core.Application.Common.Validation;
using FluentValidation;
namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.CreateEducation;

public class CreateEducationCommandValidator : AbstractValidator<CreateEducationCommand>
{
    public CreateEducationCommandValidator()
    {
        RuleFor(x => x.CreateEducationDTO)
                .NotNull()
                .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.CreateEducationDTO.Institute)
            .NameRules();

        RuleFor(x => x.CreateEducationDTO.FieldOfStudy)
           .NameRules();

        RuleFor(x => x.CreateEducationDTO.EndDate)
           .MustBeAfter(x => x.CreateEducationDTO.StartDate);

        RuleFor(x => x.CreateEducationDTO.EmployeeId)
                .RequiredGuid();

        RuleFor(x => x.CreateEducationDTO.DegreeId)
                .RequiredGuid();
    }
}
