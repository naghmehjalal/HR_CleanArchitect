using Core.Domain.Entities.Organization;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;

namespace Infrastructure.Persistence.Configurations.Organization;
public class DepartmentConfiguration :AuditableEntityConfiguration<Department>
{
    public override void Configure(EntityTypeBuilder<Department> builder)
    {
        base.Configure(builder);

       // builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(NameConsts.MaxLength).IsRequired();
        builder.HasIndex(x => x.Name)
               .IsUnique()
               .HasFilter("[IsDeleted] = 0");

        builder.HasMany( p => p.Positions)
            .WithOne(p => p.Department)
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
