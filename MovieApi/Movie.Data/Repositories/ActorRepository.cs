using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;
using Movie.Core.DTOs;
using Movie.Data.Extensions;

namespace Movie.Data.Repositories;

public class ActorRepository : RepositoryBase<Actor>, IActorRepository
{
    public ActorRepository(MovieApiContext context) : base(context)
    {
    }

    public async Task<(IEnumerable<Actor> Items, int TotalItems)> GetAllAsync(PagingParameters paging)
    {
        return await Context.Actors.OrderBy(a => a.Id).ToPageAsync(paging);
    }

    public Task<Actor?> GetAsync(int id)
    {
        return Context.Actors.FirstOrDefaultAsync(actor => actor.Id == id);
    }

    public Task<bool> AnyAsync(int id)
    {
        return Context.Actors.AnyAsync(actor => actor.Id == id);
    }

    public Task<bool> IsInMovieAsync(int movieId, int actorId)
    {
        return Context.MovieActors.AnyAsync(link => link.MovieId == movieId && link.ActorId == actorId);
    }

    public void AddToMovie(MovieActor movieActor)
    {
        Context.MovieActors.Add(movieActor);
    }

    public async Task<int> CountInMovieAsync(int movieId)
    {
        return await Context.MovieActors.CountAsync(ma => ma.MovieId == movieId);
    }
}
