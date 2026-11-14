using Core.Application.DTOs.HR.Leaves.LeaveRequest;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Queries.GetLeaveRequestList;

public class GetLeaveRequestListQueryHandler(
    ILeaveRequestRepository leaveRequestRepository,
    IMapper mapper) : IRequestHandler<GetLeaveRequestListQuery, IReadOnlyList<LeaveRequestListDTO>>
{
    public async Task<IReadOnlyList<LeaveRequestListDTO>> Handle(
        GetLeaveRequestListQuery request, CancellationToken cancellationToken)
    {
        var leaveRequests = await leaveRequestRepository.GetAllWithDetailsAsync(cancellationToken);
        return mapper.Map<IReadOnlyList<LeaveRequestListDTO>>(leaveRequests);
    }
}