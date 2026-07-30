using Core.Application.DTOs.HR.Employees.EmployeePosition;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeeListPosition;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionList
{
    public class GetEmployeePositionListQueryHandler : IRequestHandler<GetEmployeePositionListQuery, IReadOnlyList<EmployeePositionListDTO>>
    {
        private readonly IEmployeePositionRepository _repository;
        private readonly IMapper _mapper;
        public GetEmployeePositionListQueryHandler(IEmployeePositionRepository repository
            , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<EmployeePositionListDTO>> Handle(GetEmployeePositionListQuery request, CancellationToken cancellationToken)
        {
            var employeePositionList = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IReadOnlyList<EmployeePositionListDTO>>(employeePositionList);
        }
    }
}
