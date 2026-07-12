using Core.Domain.Entities.Leave_Management;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;

namespace Infrastructure.Persistence.Configurations.Leaves;
public class LeaveRequestConfiguration : AuditableEntityConfiguration<LeaveRequest>
{
    public override void  Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        builder.ToTable("LeaveRequests");
      
        builder.Property(x => x.StartDate).IsRequired();
        builder.Property(x => x.EndDate).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(DescriptionConsts.MaxLength);
        builder.Property(x => x.Status).HasConversion<string>().IsRequired();

        builder.HasOne(x => x.Employee)
               .WithMany(x => x.LeaveRequests)
               .HasForeignKey(x => x.EmployeeId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.LeaveType)
               .WithMany(x => x.LeaveRequests)
               .HasForeignKey(x => x.LeaveTypeId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.EmployeeId);
        builder.HasIndex(x => x.LeaveTypeId);
        builder.HasIndex(x => x.Status);
    }

}
