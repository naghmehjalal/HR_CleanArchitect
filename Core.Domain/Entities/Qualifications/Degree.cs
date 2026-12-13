using Core.Domain.Common;
using Core.Domain.Entities.Employees;

namespace Core.Domain.Entities.Qualifications;

public class Degree : AuditableEntity
{
    public string Title { get; set; } = null!;

    public ICollection<EmployeeEducation> EmployeeEducations { get; set; } = new List<EmployeeEducation>();
}