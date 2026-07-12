using Core.Domain.Entities.Qualifications;
using Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;
namespace Infrastructure.Persistence.Configurations.Qualifications;
public class EducationConfiguration : AuditableEntityConfiguration<Education>
{
    public override void Configure(EntityTypeBuilder<Education> builder)
    {
        base.Configure(builder);
       // builder.HasKey(x => x.Id);
        builder.Property(x => x.Institute).HasMaxLength(NameConsts.MaxLength).IsRequired();
        builder.Property(x => x.FieldOfStudy).HasMaxLength(NameConsts.MaxLength).IsRequired();
        builder.Property(x => x.StartDate).IsRequired();
        builder.Property(x => x.EndDate).IsRequired();
       
        // Employee => Educations
        builder.HasOne(x => x.Employee)
               .WithMany(x => x.Educations)
               .HasForeignKey(x => x.EmployeeId)
               .OnDelete(DeleteBehavior.Restrict);

        // Degree => Educations
        builder.HasOne(x => x.Degree)
               .WithMany(x => x.Educations)
               .HasForeignKey(x => x.DegreeId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.EmployeeId);
        builder.HasIndex(x => x.DegreeId);
    }
}
