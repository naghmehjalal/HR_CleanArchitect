namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.ApproveLeaveRequest;

public class ApproveLeaveRequestCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}