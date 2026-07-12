using Core.Domain.Common;
using Core.Domain.Entities.Leave_Management;
using Core.Domain.Entities.Qualifications;
using Core.Domain.Enums;

namespace Core.Domain.Entities.Employees;
public class Employee : AuditableEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;

    public Gender Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public byte[] RowVersion { get; set; }=null!;
    public ICollection<EmployeePosition> EmployeePositions { get; set; } = new List<EmployeePosition>();
    public ICollection<Education> Educations { get; set; } = new List<Education>();
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
}
