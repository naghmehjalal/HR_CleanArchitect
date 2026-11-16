using Core.Application.DTOs.HR.Leaves.LeaveType;

namespace Core.Application.Features.HRManager.Leaves.LeaveType.Queries.GetLeaveTypeById;

public class GetLeaveTypeByIdQueryHandler(
    ILeaveTypeRepository repository,
    IMapper mapper)
    : IRequestHandler<GetLeaveTypeByIdQuery, Result<LeaveTypeDetailsDTO>>
{
    public async Task<Result<LeaveTypeDetailsDTO>> Handle(
        GetLeaveTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var leaveType = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (leaveType is null)
            return Result<LeaveTypeDetailsDTO>.Failure(
                Error.NotFoundById("LeaveType", request.Id));

        return Result<LeaveTypeDetailsDTO>.Success(
            mapper.Map<LeaveTypeDetailsDTO>(leaveType));
    }
}