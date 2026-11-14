using Core.Domain.Entities.Organization;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;

namespace Infrastructure.Persistence.Configurations.Organization;
public class PositionConfiguration : AuditableEntityConfiguration<Position>
{
    public override void Configure(EntityTypeBuilder<Position> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.Title)
               .HasMaxLength(NameConsts.MaxLength)
               .IsRequired();

        builder.Property(x => x.Description)
               .HasMaxLength(DescriptionConsts.MaxLength);

        builder.HasIndex(x => new { x.DepartmentId, x.Title })
               .IsUnique()
               .HasFilter("[IsDeleted] = 0");

        builder.HasMany(x => x.EmployeePositions)
               .WithOne(p => p.Position)
               .HasForeignKey(x => x.PositionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Department)
               .WithMany(d => d.Positions)
               .HasForeignKey(x => x.DepartmentId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}