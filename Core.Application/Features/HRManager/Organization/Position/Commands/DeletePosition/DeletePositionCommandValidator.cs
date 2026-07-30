using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.DeletePosition
{
    public class DeletePositionCommandValidator : AbstractValidator<DeletePositionCommand>
    {
        public DeletePositionCommandValidator()
        {
            RuleFor(x => x.Id).RequiredGuid();
        }
    }
}
