using Core.Application.DTOs.Commons;
using Core.Domain.Enums;
namespace Core.Application.DTOs.HR.Employees.Employee;
public class UpdateEmployeeDTO : BaseDTO
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public Gender Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    
    //public byte[] RowVersion { get; set; } = null!;
}
