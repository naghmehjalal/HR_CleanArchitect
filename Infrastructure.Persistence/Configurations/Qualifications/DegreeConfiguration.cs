using Core.Domain.Entities.Qualifications;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;

namespace Infrastructure.Persistence.Configurations.Qualifications;

public class DegreeConfiguration : AuditableEntityConfiguration<Degree>
{
    public override void Configure(EntityTypeBuilder<Degree> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.Title)
            .HasMaxLength(NameConsts.MaxLength)
            .IsRequired();

        builder.HasIndex(x => x.Title)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasMany(x => x.Educations)
            .WithOne(x => x.Degree)
            .HasForeignKey(x => x.DegreeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}