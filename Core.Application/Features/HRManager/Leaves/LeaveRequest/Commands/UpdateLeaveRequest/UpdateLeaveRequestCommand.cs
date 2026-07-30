using Core.Application.DTOs.HR.Leaves.LeaveRequest;
namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.UpdateLeaveRequest;

public class UpdateLeaveRequestCommand : IRequest<BaseCommandResponse>
{
    public UpdateLeaveRequestDTO UpdateLeaveRequestDTO { get; set; } = null!;
}
