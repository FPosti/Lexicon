using Movie.Contracts;

namespace MovieApi.BackgroundServices;

// Körs i bakgrunden så länge appen kör: en gång vid start och sedan var tionde minut.
public class OldMovieReviewCleanupService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OldMovieReviewCleanupService> _logger;

    public OldMovieReviewCleanupService(IServiceScopeFactory scopeFactory, ILogger<OldMovieReviewCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        do
        {
            try
            {
                // En bakgrundstjänst är singleton, men IServiceManager är scoped.
                // Därför skapas ett eget kortlivat scope för varje körning.
                using var scope = _scopeFactory.CreateScope();
                var services = scope.ServiceProvider.GetRequiredService<IServiceManager>();

                var removed = await services.Reviews.RemoveExcessReviewsFromOldMoviesAsync();
                _logger.LogInformation("Review cleanup finished: {Removed} review(s) removed.", removed);
            }
            catch (Exception ex)
            {
                // En misslyckad körning får inte stoppa tjänsten.
                _logger.LogError(ex, "Review cleanup failed.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
