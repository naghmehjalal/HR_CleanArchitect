using Core.Application.DTOs.HR.Organization.Position;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.UpdatePosition
{
    public class UpdatePositionCommand :IRequest<Result>
    {
        public Guid Id { get; set; }
        public UpdatePositionDTO UpdatePositionDTO { get; set; } = null!;
    }
}
