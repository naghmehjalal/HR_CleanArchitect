using Core.Application.DTOs.HR.Employees.Employee;

namespace Core.Application.Features.HRManager.Employees.Employee.Queries.GetEmployeeList
{
    public class GetEmployeeListQuery : IRequest<IReadOnlyList<EmployeeListDTO>>
    {
    }
}
