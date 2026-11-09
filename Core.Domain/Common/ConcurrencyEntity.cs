namespace Core.Domain.Common;
public abstract class ConcurrencyEntity : AuditableEntity
{
    public byte[] RowVersion { get; set; } = null!;
}
