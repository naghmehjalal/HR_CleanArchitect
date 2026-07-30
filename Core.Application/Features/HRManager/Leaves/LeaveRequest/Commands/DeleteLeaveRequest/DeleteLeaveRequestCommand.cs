namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.DeleteLeaveRequest;

public class DeleteLeaveRequestCommand :IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }
}
