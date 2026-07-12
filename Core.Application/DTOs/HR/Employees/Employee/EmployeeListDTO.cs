using Core.Application.DTOs.Commons;
namespace Core.Application.DTOs.HR.Employees.Employee;
public class EmployeeListDTO : BaseDTO
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Email { get; set; }
}
