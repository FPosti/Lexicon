using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Data.Extensions;

namespace Movie.Data.Repositories;

public class MovieRepository : RepositoryBase<VideoMovie>, IMovieRepository
{
    public MovieRepository(MovieApiContext context) : base(context)
    {
    }

    public async Task<(IEnumerable<VideoMovie> Items, int TotalItems)> GetAllAsync(MovieQueryParameters parameters)
    {
        // Bygg frågan med de filter som klienten har angett.
        var query = GetMoviesWithSummary();

        if (!string.IsNullOrWhiteSpace(parameters.Genre))
        {
            var genre = parameters.Genre.ToLower();
            query = query.Where(movie => movie.Genre.Name.ToLower() == genre);
        }

        if (parameters.Year is int year)
        {
            query = query.Where(movie => movie.Year == year);
        }

        if (!string.IsNullOrWhiteSpace(parameters.Actor))
        {
            var actor = parameters.Actor.ToLower();
            query = query.Where(movie => movie.MovieActors.Any(link => link.Actor.Name.ToLower() == actor));
        }

        // En fast ordning gör att sidindelningen blir förutsägbar.
        return await query.OrderBy(movie => movie.Id).ToPageAsync(parameters);
    }

    public Task<VideoMovie?> GetAsync(int id)
    {
        return GetMoviesWithSummary().FirstOrDefaultAsync(movie => movie.Id == id);
    }

    public Task<VideoMovie?> GetWithDetailsAsync(int id)
    {
        return GetMoviesWithSummary()
            .Include(movie => movie.MovieDetails)
            .Include(movie => movie.Reviews)
            .Include(movie => movie.MovieActors).ThenInclude(link => link.Actor)
            // EF Core delar upp hämtningen så att skådespelare och recensioner kan läsas separat.
            .AsSplitQuery()
            .FirstOrDefaultAsync(movie => movie.Id == id);
    }

    public Task<bool> AnyAsync(int id)
    {
        return Context.Movies.AnyAsync(movie => movie.Id == id);
    }

    private IQueryable<VideoMovie> GetMoviesWithSummary()
    {
        return Context.Movies
            .Include(movie => movie.Genre)
            .Include(movie => movie.Director)
            .Include(movie => movie.Country);
    }

    public async Task<bool> TitleExistsAsync(string title, int? exceptMovieId = null)
    {
        // Jämför titlar utan att skilja på stora och små bokstäver.
        var lower = title.ToLowerInvariant();
        return await Context.Movies.AnyAsync(m =>
            m.Title.ToLower() == lower &&
            (exceptMovieId == null || m.Id != exceptMovieId));
    }

    public Task<List<VideoMovie>> GetOldMoviesWithTooManyReviewsAsync(int lastOldYear, int maxReviews)
    {
        // Filmer från lastOldYear eller tidigare som har fler recensioner än tillåtet, med recensionerna inlästa.
        return Context.Movies
            .Include(movie => movie.Reviews)
            .Where(movie => movie.Year <= lastOldYear && movie.Reviews.Count > maxReviews)
            .ToListAsync();
    }
}
