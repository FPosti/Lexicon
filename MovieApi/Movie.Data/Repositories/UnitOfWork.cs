using System.Data;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;

namespace Movie.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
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
        // Håll kontroll och sparning ihop, till exempel när flera anrop lägger till recensioner samtidigt.
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var result = await operation();
        // Bekräfta transaktionen först när hela operationen har lyckats.
        await transaction.CommitAsync();
        return result;
    }
}
