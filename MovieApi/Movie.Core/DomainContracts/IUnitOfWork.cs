namespace Movie.Core.DomainContracts;

// Samlar de repositories som en tjänst behöver och ger dem en gemensam sparning.
public interface IUnitOfWork
{
    IMovieRepository Movies { get; }
    IReviewRepository Reviews { get; }
    IActorRepository Actors { get; }
    IGenreRepository Genres { get; }
    IDirectorRepository Directors { get; }
    ICountryRepository Countries { get; }
    IReportRepository Reports { get; }
    Task CompleteAsync();
    // Operationen kan köras flera gånger om databasen avbryter den. Den får därför bara ändra data i databasen.
    Task ExecuteSerializableAsync(Func<Task> operation);
    Task<T> ExecuteSerializableAsync<T>(Func<Task<T>> operation);
}
