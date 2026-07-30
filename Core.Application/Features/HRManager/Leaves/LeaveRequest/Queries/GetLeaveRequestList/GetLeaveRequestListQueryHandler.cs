using Core.Application.DTOs.HR.Employees.Employee;
using Core.Application.DTOs.HR.Leaves.LeaveRequest;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Queries.GetLeaveRequestList
{
    public class GetLeaveRequestListQueryHandler : IRequestHandler<GetLeaveRequestListQuery, IReadOnlyList<LeaveRequestListDTO>>
    {
        private readonly ILeaveRequestRepository _repository;
        private readonly IMapper _mapper;
        public GetLeaveRequestListQueryHandler(ILeaveRequestRepository repository,
                        IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<LeaveRequestListDTO>> Handle(GetLeaveRequestListQuery request, CancellationToken cancellationToken)
        {
            var leaveList = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IReadOnlyList<LeaveRequestListDTO>>(leaveList);
        }
    }
}
