using Core.Domain.Common;
using Core.Domain.Entities.Qualifications;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Qualifications;

public class EducationConfiguration : AuditableEntityConfiguration<Education>
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public override void Configure(EntityTypeBuilder<Education> builder)
    {
        base.Configure(builder);

        builder.ToTable("Educations");

        builder.Property(x => x.Institute)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(x => x.FieldOfStudy)
               .IsRequired()
               .HasMaxLength(200);

        // جلوگیری از ثبت تکراری یک مؤسسه و رشته‌ی یکسان
        builder.HasIndex(x => new { x.Institute, x.FieldOfStudy })
               .IsUnique()
               .HasFilter("[IsDeleted] = 0");

        builder.HasMany(x => x.EmployeeEducations)
               .WithOne(x => x.Education)
               .HasForeignKey(x => x.EducationId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Education { Id = EducationIds.TehranCE, Institute = "دانشگاه تهران", FieldOfStudy = "مهندسی کامپیوتر", CreatedAtUtc = SeedDate, IsDeleted = false },
            new Education { Id = EducationIds.SharifCE, Institute = "دانشگاه صنعتی شریف", FieldOfStudy = "مهندسی کامپیوتر", CreatedAtUtc = SeedDate, IsDeleted = false },
            new Education { Id = EducationIds.AzadAcc, Institute = "دانشگاه آزاد اسلامی", FieldOfStudy = "حسابداری", CreatedAtUtc = SeedDate, IsDeleted = false }
        );
    }
}