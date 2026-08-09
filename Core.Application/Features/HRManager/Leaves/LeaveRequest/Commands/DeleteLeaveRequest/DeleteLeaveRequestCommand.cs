namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.DeleteLeaveRequest;

public class DeleteLeaveRequestCommand :IRequest<Result>
{
    public Guid Id { get; set; }
}
