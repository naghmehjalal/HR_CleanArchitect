using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.CreateEducation;

public class CreateEducationCommandValidator : AbstractValidator<CreateEducationCommand>
{
   public CreateEducationCommandValidator()
    {
        RuleFor(x => x.CreateEducationDTO)
            .NotNull()
            .WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.CreateEducationDTO.Institute).NameRules();
                RuleFor(x => x.CreateEducationDTO.FieldOfStudy).NameRules();
            });
    }
}