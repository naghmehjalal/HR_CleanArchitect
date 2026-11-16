using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.CreateEducation;

public class CreateEducationCommandValidator : AbstractValidator<CreateEducationCommand>
{
    private static readonly DateOnly MinDate = new(1900, 1, 1);

    public CreateEducationCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.CreateEducationDTO)
            .NotNull()
            .WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.CreateEducationDTO.Institute).NameRules();
                RuleFor(x => x.CreateEducationDTO.FieldOfStudy).NameRules();

                RuleFor(x => x.CreateEducationDTO.EmployeeId).RequiredGuid();
                RuleFor(x => x.CreateEducationDTO.DegreeId).RequiredGuid();

                RuleFor(x => x.CreateEducationDTO.StartDate)
                    .Must(d => d >= MinDate)
                    .WithMessage("تاریخ شروع نمی‌تواند قبل از ۱۹۰۰ باشد.");

                RuleFor(x => x.CreateEducationDTO.EndDate)
                    .Must((cmd, end) => end >= cmd.CreateEducationDTO.StartDate)
                    .WithMessage("تاریخ پایان نمی‌تواند قبل از تاریخ شروع باشد.")
                    .Must(end => end <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
                    .WithMessage("تاریخ پایان نمی‌تواند در آینده باشد.");
            });
    }
}