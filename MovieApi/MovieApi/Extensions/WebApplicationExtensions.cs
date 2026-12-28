using Microsoft.AspNetCore.Identity;
using Movie.Data;
using Movie.Data.Identity;
using Movie.Data.Seed;

namespace MovieApi.Extensions;

public static class WebApplicationExtensions
{
    public static async Task SeedDataAsync(this WebApplication app)
    {
        // Vid uppstart skapar vi ett eget scope för databaskontexten.
        await using var scope = app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<MovieApiContext>();
        await SeedData.InitAsync(context);
    }

    // Rollerna behövs alltid. Administratören skapas eller uppdateras bara om det finns ett lösenord i konfigurationen.
    public static async Task SeedIdentityAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        await IdentitySeeder.SeedRolesAsync(services.GetRequiredService<RoleManager<ApplicationRole>>());

        var email = app.Configuration["AdminUser:Email"];
        var password = app.Configuration["AdminUser:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            app.Logger.LogWarning("No admin account was seeded: 'AdminUser:Email' or 'AdminUser:Password' is not set.");
            return;
        }

        var userName = app.Configuration["AdminUser:UserName"] ?? email;
        await IdentitySeeder.SeedAdminAsync(
            services.GetRequiredService<UserManager<ApplicationUser>>(), userName, email, password);
    }
}
