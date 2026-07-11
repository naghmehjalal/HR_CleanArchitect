using Core.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;

namespace Infrastructure.Persistence.Common;

public class AuditableEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : AuditableEntity
{

   public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
           .IsRequired(true);

        builder.Property(e => e.CreatedAtUtc)
         .HasColumnType("datetimeoffset");

        builder.Property(e => e.CreatedBy)
            .HasMaxLength(UserIdConsts.MaxLength)
            .IsRequired(false);

        builder.Property(e => e.ModifiedAtUtc)
             .HasColumnType("datetimeoffset");

        builder.Property(e => e.ModifiedBy)
            .HasMaxLength(UserIdConsts.MaxLength)
            .IsRequired(false);

        builder.Property(e => e.IsDeleted)
         .HasDefaultValue(false)
         .IsRequired(true);

        builder.Property(e => e.DeletedAtUtc)
            .HasColumnType("datetimeoffset");

        builder.Property(e => e.DeletedBy)
            .HasMaxLength(UserIdConsts.MaxLength)
            .IsRequired(false);
    }
}
