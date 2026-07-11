using Core.Domain.Entities.Employees;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;
namespace Infrastructure.Persistence.Configurations.Employees;
public class EmployeeConfiguration : AuditableEntityConfiguration<Employee>
{
    public override void Configure(EntityTypeBuilder<Employee> builder)
    {
        base.Configure(builder);

        //builder.HasKey(e => e.Id);
        builder.Property(e => e.FirstName).HasMaxLength(NameConsts.MaxLength).IsRequired();
        builder.Property(e => e.LastName).HasMaxLength(NameConsts.MaxLength).IsRequired();
        builder.Property(e => e.Email).HasMaxLength(EmailConsts.MaxLength);
        builder.Property(e => e.PhoneNumber).HasMaxLength(PhoneConsts.MaxLength);
        builder.Property(e => e.Address).HasMaxLength(AddressConsts.MaxLength);
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasIndex(x => x.Email);
        builder.HasIndex(x => x.PhoneNumber);


        builder.HasMany(x => x.EmployeePositions)
               .WithOne(e => e.Employee)
               .HasForeignKey("EmployeeId")
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Educations)
                .WithOne(e => e.Employee)
                .HasForeignKey("EmployeeId")
                .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.LeaveRequests)
               .WithOne(e => e.Employee)
               .HasForeignKey("EmployeeId")
               .OnDelete(DeleteBehavior.Cascade);
    }
}
