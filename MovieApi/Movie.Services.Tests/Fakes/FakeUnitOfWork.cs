using Movie.Core.DomainContracts;

namespace Movie.Services.Tests.Fakes;

// Testerna ger tjänsten en IUnitOfWork som använder listor i minnet som datalager.
internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public FakeMovieRepository FakeMovies { get; } = new();
    public FakeReviewRepository FakeReviews { get; } = new();
    public FakeGenreRepository FakeGenres { get; } = new();
    public FakeDirectorRepository FakeDirectors { get; } = new();
    public FakeCountryRepository FakeCountries { get; } = new();

    // Räknaren visar om tjänsten försökte spara, även när testet använder en lista.
    public int SaveCount { get; private set; }

    public IMovieRepository Movies => FakeMovies;
    public IReviewRepository Reviews => FakeReviews;
    public IGenreRepository Genres => FakeGenres;
    public IDirectorRepository Directors => FakeDirectors;
    public ICountryRepository Countries => FakeCountries;
    // Testerna i projektet behöver bara de repositories som finns ovan.
    public IActorRepository Actors => throw new NotSupportedException();
    public IReportRepository Reports => throw new NotSupportedException();

    // I testerna körs operationen direkt. Databastransaktionen används av den riktiga implementationen.
    public Task ExecuteSerializableAsync(Func<Task> operation) => operation();

    public Task<T> ExecuteSerializableAsync<T>(Func<Task<T>> operation) => operation();

    public Task CompleteAsync()
    {
        SaveCount++;

        foreach (var movie in FakeMovies.Movies)
        {
            if (FakeGenres.Genres.Find(genre => genre.Id == movie.GenreId) is { } genre)
            {
                movie.Genre = genre;
            }
        }

        return Task.CompletedTask;
    }
}
