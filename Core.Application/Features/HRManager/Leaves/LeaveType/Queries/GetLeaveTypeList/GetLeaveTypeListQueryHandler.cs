using Core.Application.DTOs.HR.Leaves.LeaveType;
namespace Core.Application.Features.HRManager.Leaves.LeaveType.Queries.GetLeaveTypeList;

public class GetLeaveTypeListQueryHandler : IRequestHandler<GetLeaveTypeListQuery, IReadOnlyList<LeaveTypeListDTO>>
{
    private readonly ILeaveTypeRepository _repository;
    private readonly IMapper _mapper;

    public GetLeaveTypeListQueryHandler(ILeaveTypeRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<LeaveTypeListDTO>> Handle(GetLeaveTypeListQuery request, CancellationToken cancellationToken)
    {
        var leaveList = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<LeaveTypeListDTO>>(leaveList);
    }
}
