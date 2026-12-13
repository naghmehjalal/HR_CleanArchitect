using Core.Application.DTOs.HR.Employees.Employee;
using Core.Application.DTOs.HR.Employees.EmployeeEducation;
using Core.Domain.Entities.Employees;

namespace Core.Application.Features.HRManager.Employees.Employee.Queries.GetEmployeeById;

public class GetEmployeeByIdQueryHandler(IEmployeeRepository repository, IMapper mapper)
    : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeDetailsDTO>>
{
    public async Task<Result<EmployeeDetailsDTO>> Handle(
        GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var employee = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (employee is null)
            return Result<EmployeeDetailsDTO>.Failure(Error.NotFoundById("Employee", request.Id));

       return Result<EmployeeDetailsDTO>.Success(mapper.Map<EmployeeDetailsDTO>(employee));

    }
}
