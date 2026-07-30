using Core.Application.DTOs.HR.Organization.Position;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.UpdatePosition
{
    public class UpdatePositionCommand :IRequest<BaseCommandResponse>
    {
        public UpdatePositionDTO UpdatePositionDTO { get; set; } = null!;
    }
}
