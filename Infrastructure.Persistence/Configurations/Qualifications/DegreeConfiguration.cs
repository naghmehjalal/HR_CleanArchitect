using Core.Domain.Entities.Qualifications;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;
namespace Infrastructure.Persistence.Configurations.Qualifications;
public class DegreeConfiguration :AuditableEntityConfiguration<Degree>
{
    public override void Configure(EntityTypeBuilder<Degree> builder)
    {
        base.Configure(builder);

        //builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(NameConsts.MaxLength).IsRequired();
        builder.HasIndex(x => x.Title).IsUnique();

        builder.HasMany(p => p.Educations)
            .WithOne(p => p.Degree)
            .HasForeignKey(x => x.DegreeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
