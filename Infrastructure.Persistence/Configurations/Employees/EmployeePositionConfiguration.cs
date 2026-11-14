using Core.Domain.Entities.Employees;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Employees;

public class EmployeePositionConfiguration : AuditableEntityConfiguration<EmployeePosition>
{
    public override void Configure(EntityTypeBuilder<EmployeePosition> builder)
    {
        base.Configure(builder);

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_EmployeePositions_EndDate_After_StartDate",
            "[EndDate] IS NULL OR [EndDate] > [StartDate]"));

        builder.Property(ep => ep.StartDate).IsRequired();

        builder.Property(ep => ep.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne(ep => ep.Employee)
            .WithMany(e => e.EmployeePositions)
            .HasForeignKey(ep => ep.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ep => ep.Position)
            .WithMany(p => p.EmployeePositions)
            .HasForeignKey(ep => ep.PositionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ep => new { ep.EmployeeId, ep.PositionId, ep.StartDate })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}