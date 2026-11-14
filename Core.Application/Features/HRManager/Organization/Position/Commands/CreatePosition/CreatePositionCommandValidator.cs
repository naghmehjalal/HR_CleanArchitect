using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.CreatePosition;

public class CreatePositionCommandValidator : AbstractValidator<CreatePositionCommand>
{
    public CreatePositionCommandValidator()
    {
        RuleFor(x => x.CreatePositionDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.CreatePositionDTO.Title)
                    .NameRules();

                RuleFor(x => x.CreatePositionDTO.DepartmentId)
                    .NotEmpty().WithMessage(ValidationMessages.InvalidGuid);

                RuleFor(x => x.CreatePositionDTO.Description)
                    .MaximumLength(500) // هم‌اندازه با PositionConfiguration
                    .WithMessage("توضیحات نباید بیش از ۵۰۰ کاراکتر باشد.");
            });
    }
}