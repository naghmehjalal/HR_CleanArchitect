using Infrastructure.Identity.AspNetIdentity;
using Infrastructure.Identity.Constant;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Core.Domain.Common.Constants;

namespace Infrastructure.Identity.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.HasQueryFilter(u => !u.IsDeleted);

        builder.Property(u => u.FirstName)
            .HasMaxLength(NameConsts.MaxLength)
            .IsRequired(false);

        builder.Property(u => u.LastName)
            .HasMaxLength(NameConsts.MaxLength)
            .IsRequired(false);

        // ایندکس‌های پیش‌فرض Identity را با شرط IsDeleted بازتعریف می‌کنیم
        builder.HasIndex(u => u.NormalizedUserName)
            .HasDatabaseName("UserNameIndex")
            .IsUnique()
            .HasFilter("[NormalizedUserName] IS NOT NULL AND [IsDeleted] = 0");

        builder.HasIndex(u => u.NormalizedEmail)
            .HasDatabaseName("EmailIndex")
            .IsUnique()
            .HasFilter("[NormalizedEmail] IS NOT NULL AND [IsDeleted] = 0");

        builder.HasIndex(u => u.PhoneNumber)
            .IsUnique()
            .HasFilter("[PhoneNumber] IS NOT NULL AND [IsDeleted] = 0");

        // TODO: بعد از ساخت Seeder، این Seed حذف می‌شود (رمز ثابت در کد)
        var adminUser = new ApplicationUser
        {
            Id = Guid.Parse("2bcfc86d-56bc-45b2-b62b-01690f2a756b"),
            UserName = DefaultSetting.SeedAdminUserName,
            NormalizedUserName = DefaultSetting.SeedAdminUserName.ToUpper(),
            Email = "admin@localhost.com",
            NormalizedEmail = "ADMIN@LOCALHOST.COM",
            EmailConfirmed = true,
            //FirstName = DefaultSetting.DefaultUser,
            //LastName = DefaultSetting.DefaultUser,
            PasswordHash = "AQAAAAIAAYagAAAAEFXmZJ3yNw/rFHMiFs4ZDnZl0yGLWKC5GkT2XhYJm6TBqLFpDK4Danvuhq0e9BYvsg==",
            SecurityStamp = "2bcfc86d-56bc-45b2-b62b-01690f2a756b",
            ConcurrencyStamp = "2bcfc86d-56bc-45b2-b62b-01690f2a756b",
            IsDeleted = false
        };
        builder.HasData(adminUser);
    }
}
