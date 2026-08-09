using Core.Application.DTOs.HR.Leaves.LeaveType;
namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.UpdateLeaveType;

public class UpdateLeaveTypeCommand : IRequest<Result>
{
    public Guid Id { get; set; }
    public UpdateLeaveTypeDTO UpdateLeaveTypeDTO { get; set; } = null!;
}
