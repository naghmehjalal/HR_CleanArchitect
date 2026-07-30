using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.CreatePosition
{
    public class CreatePositionCommandValidator : AbstractValidator<CreatePositionCommand>
    {
        public CreatePositionCommandValidator()
        {
            RuleFor(x => x.CreatePositionDTO)
            .NotNull()
            .WithMessage(ValidationMessages.Required);

            RuleFor(x => x.CreatePositionDTO.Title)
                    .NameRules();
        }
    }
}
