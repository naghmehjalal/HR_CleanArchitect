using Core.Application.DTOs.HR.Employees.Employee;
namespace Core.Application.Features.HRManager.Employees.Employee.Queries.GetEmployeeList
{
    public class GetEmployeeListQueryHandler : IRequestHandler<GetEmployeeListQuery, IReadOnlyList<EmployeeListDTO>>
    {
        private readonly IEmployeeRepository _repository;
        private readonly IMapper _mapper;
        public GetEmployeeListQueryHandler(IEmployeeRepository repository
            , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<IReadOnlyList<EmployeeListDTO>> Handle(GetEmployeeListQuery request
            , CancellationToken cancellationToken)
        {
            var employeeList = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IReadOnlyList<EmployeeListDTO>>(employeeList);
        }
    }
}
