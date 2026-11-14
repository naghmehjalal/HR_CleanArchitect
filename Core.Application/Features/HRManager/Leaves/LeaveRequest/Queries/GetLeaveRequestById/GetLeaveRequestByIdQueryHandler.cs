using Core.Application.DTOs.HR.Leaves.LeaveRequest;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Queries.GetLeaveRequestById;

public class GetLeaveRequestByIdQueryHandler(
    ILeaveRequestRepository leaveRequestRepository,
    IMapper mapper) : IRequestHandler<GetLeaveRequestByIdQuery, Result<LeaveRequestDetailsDTO>>
{
    public async Task<Result<LeaveRequestDetailsDTO>> Handle(
        GetLeaveRequestByIdQuery request, CancellationToken cancellationToken)
    {
        var leaveRequest = await leaveRequestRepository.GetByIdWithDetailsAsync(
            request.Id, cancellationToken);

        if (leaveRequest is null)
            return Error.NotFoundById("LeaveRequest", request.Id);

        return mapper.Map<LeaveRequestDetailsDTO>(leaveRequest);
    }
}