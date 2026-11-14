using Core.Domain.Entities.Leaves;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;

namespace Infrastructure.Persistence.Configurations.Leaves;

public class LeaveRequestConfiguration : AuditableEntityConfiguration<LeaveRequest>
{
    public override void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        base.Configure(builder);

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_LeaveRequests_EndDate_OnOrAfter_StartDate",
            "[EndDate] >= [StartDate]"));

        builder.Property(x => x.Description)
            .HasMaxLength(DescriptionConsts.MaxLength);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne(x => x.Employee)
            .WithMany(x => x.LeaveRequests)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.LeaveType)
            .WithMany(x => x.LeaveRequests)
            .HasForeignKey(x => x.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.EmployeeId, x.StartDate, x.EndDate });
    }
}