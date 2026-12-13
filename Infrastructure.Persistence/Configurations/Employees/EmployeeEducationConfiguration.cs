using Core.Domain.Entities.Employees;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class EmployeeEducationConfiguration : IEntityTypeConfiguration<EmployeeEducation>
{
    public void Configure(EntityTypeBuilder<EmployeeEducation> builder)
    {
               builder.ToTable("EmployeeEducations", t =>
            t.HasCheckConstraint(
                "CK_EmployeeEducations_Dates",
                "[EndDate] IS NULL OR [EndDate] >= [StartDate]"));

        builder.Property(x => x.StartDate).IsRequired();
        builder.Property(x => x.EndDate).IsRequired(false);

        builder.HasIndex(x => new { x.EmployeeId, x.EducationId, x.DegreeId, x.StartDate })
               .IsUnique()
               .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.DegreeId);
        builder.HasIndex(x => x.EducationId);

        builder.HasQueryFilter(x => !x.IsDeleted && !x.Degree.IsDeleted);
    }
}