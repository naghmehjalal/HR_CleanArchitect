namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.DeleteLeaveType;
public class DeleteLeaveTypeCommand :IRequest<Result>
{
    public Guid Id { get; set; }
}
