using Core.Domain.Common;
using Core.Domain.Entities.Leave_Management;

namespace Core.Domain.Entities.Leaves;
public class LeaveType : AuditableEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public ICollection<LeaveRequest> LeaveRequests { get; set; }
     = new List<LeaveRequest>();
}
