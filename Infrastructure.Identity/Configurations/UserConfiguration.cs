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
        builder.Property(u => u.FirstName)
       .HasMaxLength(NameConsts.MaxLength)
       .IsRequired(false);

        builder.Property(u => u.LastName)
            .HasMaxLength(NameConsts.MaxLength)
            .IsRequired(false);

        //builder.Property(u => u.ProfilePictureName)
        //    .HasMaxLength(NameConsts.MaxLength)
        //    .IsRequired(false);

        builder.Property(u => u.IsDeleted);
        builder.Property(u => u.IsBlocked);

        builder.Property(u => u.CreatedBy);
  
        builder.Property(u => u.CreatedBy)
            .HasMaxLength(UserIdConsts.MaxLength)
            .IsRequired(false);

        builder.Property(u => u.ModifiedAtUtc);

        builder.Property(u => u.ModifiedBy)
            .HasMaxLength(UserIdConsts.MaxLength)
            .IsRequired(false);

        builder.HasIndex(u => u.UserName);
        builder.HasIndex(u => u.Email);
   

        var adminUser = new ApplicationUser
        {
            Id = Guid.Parse("2bcfc86d-56bc-45b2-b62b-01690f2a756b"),
            UserName = DefaultSetting.DefaultUser,
            NormalizedUserName = DefaultSetting.DefaultUser.ToUpper(),
            Email = "admin@localhost.com",
            NormalizedEmail = "ADMIN@LOCALHOST.COM",
            EmailConfirmed = true,
            FirstName = DefaultSetting.DefaultUser,
            PasswordHash = "AQAAAAIAAYagAAAAEFXmZJ3yNw/rFHMiFs4ZDnZl0yGLWKC5GkT2XhYJm6TBqLFpDK4Danvuhq0e9BYvsg==",
            SecurityStamp = "2bcfc86d-56bc-45b2-b62b-01690f2a756b",
            ConcurrencyStamp = "2bcfc86d-56bc-45b2-b62b-01690f2a756b"
        };

       // adminUser.PasswordHash = hasher.HashPassword(adminUser, "P@ssword1");

        builder.HasData(adminUser);
    }
}
