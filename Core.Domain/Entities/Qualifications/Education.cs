using Core.Domain.Common;
using Core.Domain.Entities.Employees;

namespace Core.Domain.Entities.Qualifications;

public class Education : AuditableEntity
{
    public string Institute { get; set; } = null!;
    public string FieldOfStudy { get; set; } = null!;

    public ICollection<EmployeeEducation> EmployeeEducations { get; set; } = new List<EmployeeEducation>();
}