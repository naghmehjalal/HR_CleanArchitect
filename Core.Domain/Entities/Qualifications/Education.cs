using Core.Domain.Common;
using Core.Domain.Entities.Employees;

namespace Core.Domain.Entities.Qualifications;
public class Education : AuditableEntity
{
    public string Institute { get; set; } = null!;
    public string FieldOfStudy { get; set; } = null!;
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }

    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public Guid DegreeId { get; set; }
    public Degree Degree { get; set; } = null!;
}
