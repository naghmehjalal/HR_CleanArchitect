using Core.Domain.Common;
namespace Core.Domain.Entities.Organization;
public class Department : AuditableEntity
{
    public string Name { get; set; } = null!;
    public ICollection<Position> Positions { get; set; } = new List<Position>();    
}
