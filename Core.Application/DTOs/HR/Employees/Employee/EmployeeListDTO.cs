using Core.Application.DTOs.Commons;
using Core.Domain.Enums;
namespace Core.Application.DTOs.HR.Employees.Employee;
public class EmployeeListDTO : BaseDTO
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Email { get; set; }
    public Gender Gender { get; set; }
    public string? PhoneNumber { get; set; }
}
