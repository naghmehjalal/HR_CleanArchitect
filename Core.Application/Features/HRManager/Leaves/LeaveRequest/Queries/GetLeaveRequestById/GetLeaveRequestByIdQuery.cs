using Core.Application.DTOs.HR.Leaves.LeaveRequest;
namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Queries.GetLeaveRequestById;
public class GetLeaveRequestByIdQuery : IRequest<LeaveRequestDetailsDTO>
{
    public Guid Id { get; set; }
}
