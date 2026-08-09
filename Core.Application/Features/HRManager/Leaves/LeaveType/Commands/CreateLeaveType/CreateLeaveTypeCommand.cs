using Core.Application.DTOs.HR.Leaves.LeaveType;
namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.CreateLeaveType
{
    public class CreateLeaveTypeCommand : IRequest<Result<Guid>>
    {
        public CreateLeaveTypeDTO CreateLeaveTypeDTO { get; set; } = null!;
    }
}
