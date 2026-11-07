//using Core.Application.DTOs.HR.Employees.Employee;

//namespace Core.Application.Features.HRManager.Employees.Employee.Queries.GetEmployeeById
//{
//    public class GetEmployeeByIdQuery :IRequest<EmployeeDetailsDTO>
//    {
//        public Guid Id { get; set; }
//    }
//}

using Core.Application.DTOs.HR.Employees.Employee;

public class GetEmployeeByIdQuery : IRequest<Result<EmployeeDetailsDTO>>
{
    public Guid Id { get; set; }
}