using Core.Application.Contracts;
using Core.Application.DTOs.HR.Employees.Employee;
using Core.Application.DTOs.HR.Leaves.LeaveRequest;
using Core.Application.Exceptions;
using Core.Domain.Entities.Employees;
namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Queries.GetLeaveRequestById
{
    public class GetLeaveRequestByIdQueryHandler : IRequestHandler<GetLeaveRequestByIdQuery, LeaveRequestDetailsDTO>
    {
        private readonly ILeaveRequestRepository _repository;
        private readonly IMapper _mapper;
        public GetLeaveRequestByIdQueryHandler(ILeaveRequestRepository repository,
                        IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<LeaveRequestDetailsDTO> Handle(GetLeaveRequestByIdQuery request, CancellationToken cancellationToken)
        {
            var leave = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (leave == null)
                throw new NotFoundException(nameof(LeaveRequest), request.Id);

            return _mapper.Map<LeaveRequestDetailsDTO>(leave);
        }
    }
}
