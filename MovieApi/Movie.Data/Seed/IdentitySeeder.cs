using Microsoft.AspNetCore.Identity;
using Movie.Core.Rules;
using Movie.Data.Identity;

namespace Movie.Data.Seed;

public static class IdentitySeeder
{
    public static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager)
    {
        foreach (var role in RoleNames.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                ThrowIfFailed(await roleManager.CreateAsync(new ApplicationRole(role)));
            }
        }
    }

    // Skapar administratören, eller uppdaterar kontot om användarnamnet eller lösenordet har ändrats i konfigurationen.
    // Lösenordet hashas direkt, så lösenordsreglerna gäller bara konton som skapas genom API:t.
    public static async Task SeedAdminAsync(
        UserManager<ApplicationUser> userManager, string userName, string email, string password)
    {
        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = userName, Email = email, FullName = "Admin User" };
            admin.PasswordHash = userManager.PasswordHasher.HashPassword(admin, password);
            ThrowIfFailed(await userManager.CreateAsync(admin));
            ThrowIfFailed(await userManager.AddToRoleAsync(admin, RoleNames.Admin));
            return;
        }

        if (admin.UserName == userName && await userManager.CheckPasswordAsync(admin, password))
        {
            return;
        }

        admin.UserName = userName;
        admin.PasswordHash = userManager.PasswordHasher.HashPassword(admin, password);
        ThrowIfFailed(await userManager.UpdateAsync(admin));
    }

    private static void ThrowIfFailed(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var message = string.Join(" ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Could not seed Identity: {message}");
        }
    }
}
