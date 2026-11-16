using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.UpdateEducation;

public class UpdateEducationCommandValidator : AbstractValidator<UpdateEducationCommand>
{
    private static readonly DateOnly MinDate = new(1900, 1, 1);

    public UpdateEducationCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.Id).RequiredGuid();

        RuleFor(x => x.UpdateEducationDTO)
            .NotNull()
            .WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdateEducationDTO.Institute).NameRules();
                RuleFor(x => x.UpdateEducationDTO.FieldOfStudy).NameRules();
                RuleFor(x => x.UpdateEducationDTO.DegreeId).RequiredGuid();

                RuleFor(x => x.UpdateEducationDTO.StartDate)
                    .Must(d => d >= MinDate)
                    .WithMessage("تاریخ شروع نمی‌تواند قبل از ۱۹۰۰ باشد.");

                RuleFor(x => x.UpdateEducationDTO.EndDate)
                    .Must((cmd, end) => end >= cmd.UpdateEducationDTO.StartDate)
                    .WithMessage("تاریخ پایان نمی‌تواند قبل از تاریخ شروع باشد.")
                    .Must(end => end <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
                    .WithMessage("تاریخ پایان نمی‌تواند در آینده باشد.");
            });
    }
}