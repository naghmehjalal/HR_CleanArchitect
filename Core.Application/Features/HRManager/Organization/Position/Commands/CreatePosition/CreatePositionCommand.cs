using Core.Application.DTOs.HR.Organization.Position;
namespace Core.Application.Features.HRManager.Organization.Position.Commands.CreatePosition;
public class CreatePositionCommand : IRequest<BaseCommandResponse>
{
    public CreatePositionDTO CreatePositionDTO { get; set; } = null!;
}
