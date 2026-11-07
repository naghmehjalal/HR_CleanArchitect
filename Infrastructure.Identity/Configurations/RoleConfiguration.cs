using Infrastructure.Identity.AspNetIdentity;
using Infrastructure.Identity.Constant;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Identity.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            //builder.HasData(
            //        new ApplicationRole
            //        {
            //            Id = Guid.Parse("cb275765-1cac-4652-a03f-f8871dd575d1"),
            //            Name = DefaultSetting.DefaultRole,
            //            NormalizedName = DefaultSetting.DefaultRole.ToUpper(),
            //            ConcurrencyStamp = "cb275765-1cac-4652-a03f-f8871dd575d1"
            //        }
            //    );
        }
    }
}
