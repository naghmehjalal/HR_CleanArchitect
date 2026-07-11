using Core.Domain.Entities.Employees;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence.Configurations.Employees;
public class EmployeePositionConfiguration : AuditableEntityConfiguration<EmployeePosition>
{
    public override void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<EmployeePosition> builder)
    {
        base.Configure(builder);
        //builder.HasKey(ep => ep.Id);
        builder.Property(ep => ep.Status).IsRequired();
        builder.Property(ep => ep.StartDate).IsRequired();
        builder.Property(ep => ep.EndDate).IsRequired(false);
        builder.Property(ep => ep.Status).HasConversion<string>().IsRequired();
       
        builder.HasOne(ep => ep.Employee)
            .WithMany(e => e.EmployeePositions)
            .HasForeignKey(ep => ep.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
       
        builder.HasOne(ep => ep.Position)
               .WithMany(p => p.EmployeePositions)
               .HasForeignKey(ep => ep.PositionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ep => new { ep.EmployeeId, ep.PositionId, ep.StartDate });
    }
}