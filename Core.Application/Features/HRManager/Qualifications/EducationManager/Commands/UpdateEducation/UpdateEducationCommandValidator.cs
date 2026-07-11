using Core.Application.Common.Validation;
using FluentValidation;
namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.UpdateEducation;
public class UpdateEducationCommandValidator :AbstractValidator<UpdateEducationCommand>
{
    public UpdateEducationCommandValidator()
    {
        RuleFor(x => x.UpdateEducationDTO)
           .NotNull()
           .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.UpdateEducationDTO.Id)
           .RequiredGuid();

        RuleFor(x => x.UpdateEducationDTO.Institute)
            .NameRules();

        RuleFor(x => x.UpdateEducationDTO.FieldOfStudy)
           .NameRules();

        RuleFor(x => x.UpdateEducationDTO.EndDate)
           .MustBeAfter(x => x.UpdateEducationDTO.StartDate);

        RuleFor(x => x.UpdateEducationDTO.EmployeeId)
                .RequiredGuid();

        RuleFor(x => x.UpdateEducationDTO.DegreeId)
                .RequiredGuid();
    }
}
