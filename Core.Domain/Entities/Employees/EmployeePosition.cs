using Core.Domain.Common;
using Core.Domain.Entities.Organization;
using Core.Domain.Enums;

namespace Core.Domain.Entities.Employees;

public class EmployeePosition : AuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Guid PositionId { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; } 
    public Status Status { get; set; }

    public Employee Employee { get; set; } = null!;
    public Position Position { get; set; } = null!;
}
