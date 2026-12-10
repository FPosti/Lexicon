using Movie.Data;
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
}
