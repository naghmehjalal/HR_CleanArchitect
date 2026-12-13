using Core.Application.DTOs.HR.Employees.Employee;
public class GetEmployeeByIdQuery : IRequest<Result<EmployeeDetailsDTO>>
{
    public Guid Id { get; set; }
}