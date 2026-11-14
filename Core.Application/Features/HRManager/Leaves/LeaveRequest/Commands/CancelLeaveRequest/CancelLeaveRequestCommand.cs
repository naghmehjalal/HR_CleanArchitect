namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.CancelLeaveRequest;

public class CancelLeaveRequestCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}
