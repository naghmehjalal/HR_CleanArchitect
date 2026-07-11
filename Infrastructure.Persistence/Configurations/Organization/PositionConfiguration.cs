using Core.Domain.Entities.Organization;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Organization;
public class PositionConfiguration : AuditableEntityConfiguration<Position>
{
    public override void Configure(EntityTypeBuilder<Position> builder)
    {
        base.Configure(builder);
        //builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired();
        builder.Property(x => x.Description).IsRequired();

        builder.HasMany(x => x.EmployeePositions)
            .WithOne(p => p.Position)
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Department)
           .WithMany(p => p.Positions)
           .HasForeignKey(x => x.DepartmentId)
           .OnDelete(DeleteBehavior.Restrict);
    }
}
