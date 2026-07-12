using Core.Domain.Common;
using Core.Domain.Entities.Employees;
using Core.Domain.Entities.Leaves;
using Core.Domain.Enums;

namespace Core.Domain.Entities.Leave_Management;

public class LeaveRequest : AuditableEntity
{
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string? Description { get; set; }
    public LeaveRequestStatus Status { get; set; }
    public Guid LeaveTypeId { get; set; }
    public Guid EmployeeId { get; set; }
    public LeaveType LeaveType { get; set; } = null!;
    public Employee Employee { get; set; }=null!;
}
