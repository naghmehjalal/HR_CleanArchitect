namespace Core.Domain.Common;
public class ConcurrencyEntity : AuditableEntity
{
    public byte[] RowVersion { get; set; } = null!;
}
