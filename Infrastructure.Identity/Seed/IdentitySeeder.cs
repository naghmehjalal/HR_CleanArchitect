using Infrastructure.Identity.AspNetIdentity;
using Infrastructure.Identity.Constant;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Identity.Seed;

public class IdentitySeeder(RoleManager<ApplicationRole> roleManager,
                            UserManager<ApplicationUser> userManager,
                            IConfiguration configuration,
                            ILogger<IdentitySeeder> logger)
{
    public async Task SeedAsync()
    {
        await SeedRolesAsync();
        await SeedAdminAsync();
    }

    private async Task SeedRolesAsync()
    {
        foreach (var name in RoleNames.Protected)
        {
            if (await roleManager.RoleExistsAsync(name)) continue;

            var result = await roleManager.CreateAsync(new ApplicationRole(name));
            if (!result.Succeeded)
                logger.LogError("Failed to seed role {Role}: {Errors}", name,
                    string.Join(", ", result.Errors.Select(e => e.Code)));
        }
    }

    private async Task SeedAdminAsync()
    {
        var email = configuration["Seed:Admin:Email"];
        var password = configuration["Seed:Admin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:Admin settings are missing; admin user was not seeded.");
            return;
        }

        // Do nothing if any admin already exists
        if ((await userManager.GetUsersInRoleAsync(RoleNames.Admin)).Count > 0) return;

        var admin = new ApplicationUser(email, DefaultSetting.SeedAdminUserName, "Admin", "Admin")
        {
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" | ", result.Errors.Select(e => e.Description)));
        }

        //var result = await userManager.CreateAsync(admin, password);
        //if (!result.Succeeded)
        //{
        //    logger.LogError("Failed to seed admin: {Errors}",
        //        string.Join(", ", result.Errors.Select(e => e.Code)));
        //    return;
        //}

        await userManager.AddToRoleAsync(admin, RoleNames.Admin);

        var roleResult = await userManager.AddToRoleAsync(admin, RoleNames.Admin);
        if (!roleResult.Succeeded)
            logger.LogError("Failed to assign admin role: {Errors}",
                string.Join(", ", roleResult.Errors.Select(e => e.Code)));
    }
}
