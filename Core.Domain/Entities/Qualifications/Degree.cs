using Core.Domain.Common;

namespace Core.Domain.Entities.Qualifications;
public class Degree:AuditableEntity
{
    public string Title { get; set; } = null!;
    public ICollection<Education> Educations { get; set; }
     = new List<Education>();
}
