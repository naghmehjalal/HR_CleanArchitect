using Core.Domain.Common;
using Core.Domain.Entities.Organization;
using Core.Domain.Enums;
namespace Core.Domain.Entities.Employees;
public class EmployeePosition : AuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Guid PositionId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public EmployeePositionStatus Status { get; set; }

    public Employee Employee { get; set; } = null!;
    public Position Position { get; set; } = null!;

    public EmployeePositionStatus CalculateStatus(DateOnly today)
    {
        if (StartDate > today)
            return EmployeePositionStatus.Pending;

        if (EndDate is not null && EndDate <= today)
            return EmployeePositionStatus.Inactive;

        return EmployeePositionStatus.Active;
    }
}