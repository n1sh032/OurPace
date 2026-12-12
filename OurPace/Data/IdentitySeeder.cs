using Microsoft.AspNetCore.Identity;

namespace OurPace.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, string? adminPassword)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        string[] roles = ["Administrator", "User"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                EnsureSuccess(result);
            }
        }

        // A development admin is optional. Set SeedAdmin:Password in User Secrets.
        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

        const string adminEmail = "admin@localhost.com";
        var admin = await userManager.FindByNameAsync(adminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Admin",
                LastName = "User",
                EmailConfirmed = true
            };

            EnsureSuccess(await userManager.CreateAsync(admin, adminPassword));
        }

        if (!await userManager.IsInRoleAsync(admin, "Administrator"))
        {
            EnsureSuccess(await userManager.AddToRoleAsync(admin, "Administrator"));
        }
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(error => error.Description)));
        }
    }
}
