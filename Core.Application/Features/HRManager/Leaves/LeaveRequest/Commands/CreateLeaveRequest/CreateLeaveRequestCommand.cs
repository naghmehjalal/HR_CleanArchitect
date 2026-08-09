using Core.Application.DTOs.HR.Leaves.LeaveRequest;
namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.CreateLeaveRequest;
public class CreateLeaveRequestCommand : IRequest<Result<Guid>>
{
    public CreateLeaveRequestDTO CreateLeaveRequestDTO { get; set; } = null!;
}
