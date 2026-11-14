namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.RejectLeaveRequest;
public class RejectLeaveRequestCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}
