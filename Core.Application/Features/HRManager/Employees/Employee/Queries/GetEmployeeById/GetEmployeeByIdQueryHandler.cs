using Core.Application.DTOs.HR.Employees.Employee;
using Core.Application.Exceptions;

namespace Core.Application.Features.HRManager.Employees.Employee.Queries.GetEmployeeById;

public class GetEmployeeByIdQueryHandler :IRequestHandler<GetEmployeeByIdQuery,EmployeeDetailsDTO>
{
    private readonly IEmployeeRepository _repository;
    private readonly IMapper _mapper;

    public GetEmployeeByIdQueryHandler(IEmployeeRepository repository
        , IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<EmployeeDetailsDTO> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var employee = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (employee == null)
            throw new NotFoundException(nameof(Employee), request.Id);

        return _mapper.Map<EmployeeDetailsDTO>(employee);
    }

}
