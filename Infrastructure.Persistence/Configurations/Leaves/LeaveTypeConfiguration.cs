using Core.Domain.Entities.Leaves;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;

namespace Infrastructure.Persistence.Configurations.Leaves;

public class LeaveTypeConfiguration : AuditableEntityConfiguration<LeaveType>
{
    public override void Configure(EntityTypeBuilder<LeaveType> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.Name)
            .HasMaxLength(NameConsts.MaxLength)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(DescriptionConsts.MaxLength);

        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasMany(x => x.LeaveRequests)
            .WithOne(x => x.LeaveType)
            .HasForeignKey(x => x.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}