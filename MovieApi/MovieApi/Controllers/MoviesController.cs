using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers;

[Route("api/movies")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly MovieApiContext _context;

    public MoviesController(MovieApiContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(
        [FromQuery] string? genre,
        [FromQuery] int? year,
        [FromQuery] string? actor)
    {
        IQueryable<Movie> query = _context.Movies;

        if (!string.IsNullOrWhiteSpace(genre))
        {
            query = query.Where(m => m.MovieGenres.Any(mg => mg.Genre.Name.ToLower() == genre.ToLower()));
        }

        if (year.HasValue)
        {
            query = query.Where(m => m.Year == year.Value);
        }

        if (!string.IsNullOrWhiteSpace(actor))
        {
            query = query.Where(m => m.MovieActors.Any(ma => ma.Actor.Name.ToLower() == actor.ToLower()));
        }

        var movies = await ToMovieDtos(query).ToListAsync();
        return Ok(movies);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        var movie = await ToMovieDtos(_context.Movies.Where(m => m.Id == id))
            .FirstOrDefaultAsync();

        if (movie == null)
        {
            return NotFound();
        }

        return Ok(movie);
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        // Select projects the movie and its related rows directly into the response DTOs.
        var movie = await _context.Movies
            .Where(m => m.Id == id)
            .Select(m => new MovieDetailDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Duration = m.Duration,
                Genres = m.MovieGenres.Select(mg => mg.Genre.Name).ToList(),
                Director = m.Director != null ? m.Director.Name : null,
                Country = m.Country != null ? m.Country.Name : null,
                Synopsis = m.MovieDetails != null ? m.MovieDetails.Synopsis : string.Empty,
                Language = m.MovieDetails != null ? m.MovieDetails.Language : string.Empty,
                Budget = m.MovieDetails != null ? m.MovieDetails.Budget : 0,
                Reviews = m.Reviews
                    .Select(r => new ReviewDto
                    {
                        Id = r.Id,
                        ReviewerName = r.ReviewerName,
                        Comment = r.Comment,
                        Rating = r.Rating
                    })
                    .ToList(),
                Actors = m.MovieActors
                    .Select(ma => new ActorDto
                    {
                        Id = ma.Actor.Id,
                        Name = ma.Actor.Name,
                        BirthYear = ma.Actor.BirthYear
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (movie == null)
        {
            return NotFound();
        }

        return Ok(movie);
    }

    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        var error = await ValidateReferencesAsync(dto.GenreIds, dto.DirectorId, dto.CountryId);
        if (error != null)
        {
            return BadRequest(error);
        }

        var movie = new Movie
        {
            Title = dto.Title,
            Year = dto.Year,
            Duration = dto.Duration,
            DirectorId = dto.DirectorId,
            CountryId = dto.CountryId,
            MovieDetails = new MovieDetails
            {
                Synopsis = dto.Synopsis,
                Language = dto.Language,
                Budget = dto.Budget
            }
        };

        foreach (var genreId in dto.GenreIds.Distinct())
        {
            movie.MovieGenres.Add(new MovieGenre { GenreId = genreId });
        }

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        var result = await ToMovieDtos(_context.Movies.Where(m => m.Id == movie.Id))
            .FirstAsync();

        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        var movie = await _context.Movies
            .Include(m => m.MovieGenres)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
        {
            return NotFound();
        }

        var error = await ValidateReferencesAsync(dto.GenreIds, dto.DirectorId, dto.CountryId);
        if (error != null)
        {
            return BadRequest(error);
        }

        movie.Title = dto.Title;
        movie.Year = dto.Year;
        movie.Duration = dto.Duration;
        movie.DirectorId = dto.DirectorId;
        movie.CountryId = dto.CountryId;

        var toRemove = movie.MovieGenres.Where(mg => !dto.GenreIds.Contains(mg.GenreId)).ToList();
        foreach (var movieGenre in toRemove)
        {
            movie.MovieGenres.Remove(movieGenre);
        }

        var existingIds = movie.MovieGenres.Select(mg => mg.GenreId).ToList();
        foreach (var genreId in dto.GenreIds.Distinct().Except(existingIds))
        {
            movie.MovieGenres.Add(new MovieGenre { GenreId = genreId });
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static IQueryable<MovieDto> ToMovieDtos(IQueryable<Movie> movies)
    {
        return movies.Select(m => new MovieDto
        {
            Id = m.Id,
            Title = m.Title,
            Year = m.Year,
            Duration = m.Duration,
            Genres = m.MovieGenres.Select(mg => mg.Genre.Name).ToList(),
            Director = m.Director != null ? m.Director.Name : null,
            Country = m.Country != null ? m.Country.Name : null
        });
    }

    private async Task<string?> ValidateReferencesAsync(List<int> genreIds, int? directorId, int? countryId)
    {
        var distinctIds = genreIds.Distinct().ToList();
        var foundGenres = await _context.Genres.CountAsync(g => distinctIds.Contains(g.Id));
        if (foundGenres != distinctIds.Count)
        {
            return "One or more genre ids do not exist.";
        }

        if (directorId.HasValue && !await _context.Directors.AnyAsync(d => d.Id == directorId.Value))
        {
            return $"Director with id {directorId} does not exist.";
        }

        if (countryId.HasValue && !await _context.Countries.AnyAsync(c => c.Id == countryId.Value))
        {
            return $"Country with id {countryId} does not exist.";
        }

        return null;
    }
}
