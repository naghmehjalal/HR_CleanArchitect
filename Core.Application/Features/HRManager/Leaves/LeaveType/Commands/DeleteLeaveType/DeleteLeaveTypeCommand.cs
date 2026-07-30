namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.DeleteLeaveType;
public class DeleteLeaveTypeCommand :IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }
}
