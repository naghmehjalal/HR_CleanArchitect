using Core.Application.DTOs.HR.Leaves.LeaveRequest;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Queries.GetLeaveRequestById;

public class GetLeaveRequestByIdQuery : IRequest<Result<LeaveRequestDetailsDTO>>
{
    public Guid Id { get; set; }
}