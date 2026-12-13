using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.UpdateEducation;

public class UpdateEducationCommandValidator : AbstractValidator<UpdateEducationCommand>
{
    public UpdateEducationCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.UpdateEducationDTO)
            .NotNull()
            .WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdateEducationDTO.Institute).NameRules();
                RuleFor(x => x.UpdateEducationDTO.FieldOfStudy).NameRules();
            });
    }
}