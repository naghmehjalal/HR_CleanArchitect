using Core.Domain.Common;
using Core.Domain.Entities.Employees;

namespace Core.Domain.Entities.Organization;
public class Position : AuditableEntity
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public Guid DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public ICollection<EmployeePosition> EmployeePositions { get; set; } = new List<EmployeePosition>();
}
