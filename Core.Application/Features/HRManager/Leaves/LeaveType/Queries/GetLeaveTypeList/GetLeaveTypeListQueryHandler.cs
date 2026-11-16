using Core.Application.DTOs.HR.Leaves.LeaveType;

namespace Core.Application.Features.HRManager.Leaves.LeaveType.Queries.GetLeaveTypeList;

public class GetLeaveTypeListQueryHandler(
    ILeaveTypeRepository repository,
    IMapper mapper)
    : IRequestHandler<GetLeaveTypeListQuery, IReadOnlyList<LeaveTypeListDTO>>
{
    public async Task<IReadOnlyList<LeaveTypeListDTO>> Handle(
        GetLeaveTypeListQuery request, CancellationToken cancellationToken)
    {
        var leaveTypes = await repository.GetAllAsync(cancellationToken);
        return mapper.Map<IReadOnlyList<LeaveTypeListDTO>>(leaveTypes);
    }
}