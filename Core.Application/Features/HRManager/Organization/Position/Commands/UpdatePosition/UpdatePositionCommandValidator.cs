using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.UpdatePosition;

public class UpdatePositionCommandValidator : AbstractValidator<UpdatePositionCommand>
{
    public UpdatePositionCommandValidator()
    {
        RuleFor(x => x.Id)
            .RequiredGuid();

        RuleFor(x => x.UpdatePositionDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdatePositionDTO.Title)
                    .NameRules();

                RuleFor(x => x.UpdatePositionDTO.Description)
                    .MaximumLength(500) // هم‌اندازه با Create و PositionConfiguration
                    .WithMessage("توضیحات نباید بیش از ۵۰۰ کاراکتر باشد.");
            });
    }
}