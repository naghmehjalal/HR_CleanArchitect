using Core.Application.DTOs.HR.Leaves.LeaveType;
using Core.Application.Exceptions;
namespace Core.Application.Features.HRManager.Leaves.LeaveType.Queries.GetLeaveTypeById;

public class GetLeaveTypeByIdQueryHandler : IRequestHandler<GetLeaveTypeByIdQuery, LeaveTypeDetailsDTO>
{
    private readonly ILeaveTypeRepository _repository;
    private readonly IMapper _mapper;

    public GetLeaveTypeByIdQueryHandler(ILeaveTypeRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<LeaveTypeDetailsDTO> Handle(GetLeaveTypeByIdQuery request, CancellationToken cancellationToken)
    {
       var leave = await _repository.GetByIdAsync(request.Id);
        if (leave == null)
            throw new NotFoundException(nameof(LeaveType), request.Id);
        return _mapper.Map<LeaveTypeDetailsDTO>(leave);
    }
}
