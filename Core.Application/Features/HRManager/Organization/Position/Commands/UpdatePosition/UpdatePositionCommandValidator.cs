using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Organization.Position.Commands.UpdatePosition;
public class UpdatePositionCommandValidator :AbstractValidator<UpdatePositionCommand>
{
    public UpdatePositionCommandValidator()
    {
        RuleFor(x => x.UpdatePositionDTO)
       .NotNull()
       .WithMessage(ValidationMessages.Required);

        RuleFor(x => x.UpdatePositionDTO.Title)
                .NameRules();
        RuleFor(x => x.UpdatePositionDTO.Id)
               .RequiredGuid();
    }
}
