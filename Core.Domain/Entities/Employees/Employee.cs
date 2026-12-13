using Core.Domain.Common;
using Core.Domain.Entities.Leaves;
using Core.Domain.Entities.Qualifications;
using Core.Domain.Enums;

namespace Core.Domain.Entities.Employees;
public class Employee : ConcurrencyEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;

    public Gender Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public ICollection<EmployeePosition> EmployeePositions { get; set; } = new List<EmployeePosition>();
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    public ICollection<EmployeeEducation> EmployeeEducations { get; set; } = new List<EmployeeEducation>();
}
