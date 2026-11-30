using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Controllers;

[Route("api/reports")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly MovieApiContext _context;

    public ReportsController(MovieApiContext context)
    {
        _context = context;
    }

    [HttpGet("movies/top5pergenre")]
    public async Task<IActionResult> GetTop5PerGenre()
    {
        var rows = await _context.MovieGenres
            .Select(mg => new
            {
                Genre = mg.Genre.Name,
                mg.Movie.Id,
                mg.Movie.Title,
                AverageRating = mg.Movie.Reviews.Average(r => (double?)r.Rating) ?? 0
            })
            .ToListAsync();

        var result = rows
            .GroupBy(row => row.Genre)
            .Select(group => new
            {
                Genre = group.Key,
                Movies = group.OrderByDescending(movie => movie.AverageRating)
                    .Take(5)
                    .ToList()
            })
            .OrderBy(group => group.Genre)
            .ToList();

        return Ok(result);
    }

    [HttpGet("movies/average-ratings")]
    public async Task<IActionResult> GetAverageRatingPerGenre()
    {
        var result = await _context.MovieGenres
            .SelectMany(mg => mg.Movie.Reviews, (mg, r) => new { Genre = mg.Genre.Name, r.Rating })
            .GroupBy(row => row.Genre)
            .Select(group => new
            {
                Genre = group.Key,
                AverageRating = group.Average(row => row.Rating),
                NumberOfReviews = group.Count()
            })
            .OrderByDescending(group => group.AverageRating)
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("actors/most-active")]
    public async Task<IActionResult> GetMostActiveActors()
    {
        var result = await _context.Movies
            .SelectMany(m => m.MovieActors)
            .GroupBy(ma => new { ma.ActorId, ma.Actor.Name })
            .Select(group => new
            {
                group.Key.ActorId,
                group.Key.Name,
                NumberOfMovies = group.Count()
            })
            .OrderByDescending(actor => actor.NumberOfMovies)
            .ThenBy(actor => actor.Name)
            .Take(5)
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("movies/with-most-reviews")]
    public async Task<IActionResult> GetMovieWithMostReviews()
    {
        var result = await _context.Movies
            .OrderByDescending(m => m.Reviews.Count)
            .Select(m => new
            {
                m.Id,
                m.Title,
                NumberOfReviews = m.Reviews.Count
            })
            .FirstOrDefaultAsync();

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpGet("genres/popular")]
    public async Task<IActionResult> GetPopularGenres()
    {
        var result = await _context.Genres
            .Select(g => new { Genre = g.Name, NumberOfMovies = g.MovieGenres.Count })
            .OrderByDescending(genre => genre.NumberOfMovies)
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("movies/longest-per-country")]
    public async Task<IActionResult> GetLongestMoviePerCountry()
    {
        var movies = await _context.Movies
            .Where(m => m.Country != null)
            .Select(m => new { Country = m.Country!.Name, m.Id, m.Title, m.Duration })
            .ToListAsync();

        var result = movies
            .GroupBy(m => m.Country)
            .Select(group => group.OrderByDescending(m => m.Duration).First())
            .OrderBy(m => m.Country)
            .ToList();

        return Ok(result);
    }
}
