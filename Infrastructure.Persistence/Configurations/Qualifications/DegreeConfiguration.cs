using Core.Domain.Common;
using Core.Domain.Entities.Qualifications;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;

public class DegreeConfiguration : AuditableEntityConfiguration<Degree>
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public override void Configure(EntityTypeBuilder<Degree> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.Title)
            .HasMaxLength(NameConsts.MaxLength)
            .IsRequired();

        builder.HasIndex(x => x.Title)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasMany(x => x.EmployeeEducations)
            .WithOne(x => x.Degree)
            .HasForeignKey(x => x.DegreeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Degree { Id = DegreeIds.Diploma, Title = "دیپلم", CreatedAtUtc = SeedDate, IsDeleted = false },
            new Degree { Id = DegreeIds.Associate, Title = "کاردانی", CreatedAtUtc = SeedDate, IsDeleted = false },
            new Degree { Id = DegreeIds.Bachelor, Title = "کارشناسی", CreatedAtUtc = SeedDate, IsDeleted = false },
            new Degree { Id = DegreeIds.Master, Title = "کارشناسی ارشد", CreatedAtUtc = SeedDate, IsDeleted = false },
            new Degree { Id = DegreeIds.Doctorate, Title = "دکتری", CreatedAtUtc = SeedDate, IsDeleted = false }
        );
    }
}