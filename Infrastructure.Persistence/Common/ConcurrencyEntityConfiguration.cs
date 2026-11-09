using Core.Domain.Common;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ConcurrencyEntityConfiguration<T> : AuditableEntityConfiguration<T>
    where T : ConcurrencyEntity
{
    public override void Configure(EntityTypeBuilder<T> builder)
    {
        base.Configure(builder);
        builder.Property(e => e.RowVersion).IsRowVersion();
    }
}