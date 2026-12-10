using Movie.Core.DTOs;
using Movie.Core.Entities;

namespace Movie.Core.DomainContracts;

public interface IActorRepository
{
    Task<(IEnumerable<Actor> Items, int TotalItems)> GetAllAsync(PagingParameters paging);
    Task<Actor?> GetAsync(int id);
    Task<bool> AnyAsync(int id);
    Task<bool> IsInMovieAsync(int movieId, int actorId);
    void Add(Actor actor);
    void Update(Actor actor);
    void AddToMovie(MovieActor movieActor);

    Task<int> CountInMovieAsync(int movieId);
}
