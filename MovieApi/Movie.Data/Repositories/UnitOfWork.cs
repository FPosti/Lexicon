using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;

namespace Movie.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    // SQL Servers felnummer när en transaktion avbryts för att två transaktioner blockerar varandra.
    private const int DeadlockErrorNumber = 1205;
    private const int MaxAttempts = 10;

    private readonly MovieApiContext _context;

    public IMovieRepository Movies { get; }
    public IReviewRepository Reviews { get; }
    public IActorRepository Actors { get; }
    public IGenreRepository Genres { get; }
    public IDirectorRepository Directors { get; }
    public ICountryRepository Countries { get; }
    public IReportRepository Reports { get; }

    public UnitOfWork(MovieApiContext context)
    {
        // Alla repositories får samma DbContext och delar därmed ändringarna för anropet.
        _context = context;
        Movies = new MovieRepository(context);
        Reviews = new ReviewRepository(context);
        Actors = new ActorRepository(context);
        Genres = new GenreRepository(context);
        Directors = new DirectorRepository(context);
        Countries = new CountryRepository(context);
        Reports = new ReportRepository(context);
    }

    public Task CompleteAsync()
    {
        return _context.SaveChangesAsync();
    }

    public Task ExecuteSerializableAsync(Func<Task> operation)
    {
        return ExecuteSerializableAsync(async () =>
        {
            await operation();
            return true;
        });
    }

    public async Task<T> ExecuteSerializableAsync<T>(Func<Task<T>> operation)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await ExecuteOnceAsync(operation);
            }
            catch (Exception exception) when (attempt < MaxAttempts && IsDeadlock(exception))
            {
                // Inget har sparats. Glöm det som lästes in och försök igen efter en kort, slumpad väntan.
                _context.ChangeTracker.Clear();
                await Task.Delay(Random.Shared.Next(10, 50 * attempt));
            }
        }
    }

    private async Task<T> ExecuteOnceAsync<T>(Func<Task<T>> operation)
    {
        // Håll kontroll och sparning ihop, till exempel när flera anrop lägger till recensioner samtidigt.
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var result = await operation();
        // Bekräfta transaktionen först när hela operationen har lyckats.
        await transaction.CommitAsync();
        return result;
    }

    // EF Core kan lägga databasfelet inuti ett annat undantag.
    private static bool IsDeadlock(Exception? exception)
    {
        for (; exception is not null; exception = exception.InnerException)
        {
            if (exception is SqlException { Number: DeadlockErrorNumber })
            {
                return true;
            }
        }

        return false;
    }
}
