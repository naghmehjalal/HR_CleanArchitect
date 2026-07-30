using Core.Domain.Common;

namespace Core.Domain.Entities.Leaves;
public class LeaveType : AuditableEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public ICollection<LeaveRequest> LeaveRequests { get; set; }
     = new List<LeaveRequest>();
}
