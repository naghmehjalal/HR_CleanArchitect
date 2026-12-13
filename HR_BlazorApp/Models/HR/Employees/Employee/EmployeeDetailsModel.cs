using HR_BlazorApp.Models.Common;
namespace HR_BlazorApp.Models.HR.Employees.Employee;
public class EmployeeDetailsModel
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public Gender Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public byte[] RowVersion { get; set; } = [];

    public string FullName => $"{FirstName} {LastName}";
}