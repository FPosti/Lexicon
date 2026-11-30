using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers;

[Route("api/actors")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly MovieApiContext _context;

    public ActorsController(MovieApiContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors()
    {
        var actors = await _context.Actors
            .Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            })
            .ToListAsync();

        return Ok(actors);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actor = await _context.Actors
            .Where(a => a.Id == id)
            .Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            })
            .FirstOrDefaultAsync();

        if (actor == null)
        {
            return NotFound();
        }

        return Ok(actor);
    }

    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto dto)
    {
        var actor = new Actor
        {
            Name = dto.Name,
            BirthYear = dto.BirthYear
        };

        _context.Actors.Add(actor);
        await _context.SaveChangesAsync();

        var result = new ActorDto
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };

        return CreatedAtAction(nameof(GetActor), new { id = actor.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, ActorCreateDto dto)
    {
        var actor = await _context.Actors.FindAsync(id);
        if (actor == null)
        {
            return NotFound();
        }

        actor.Name = dto.Name;
        actor.BirthYear = dto.BirthYear;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("/api/movies/{movieId}/actors/{actorId}")]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId, [FromQuery] string? role)
    {
        return await AddMovieActor(movieId, actorId, role ?? "Unknown");
    }

    [HttpPost("/api/movies/{movieId}/actors")]
    public async Task<IActionResult> AddActorToMovieWithRole(int movieId, MovieActorCreateDto dto)
    {
        return await AddMovieActor(movieId, dto.ActorId, dto.Role);
    }

    private async Task<IActionResult> AddMovieActor(int movieId, int actorId, string role)
    {
        var movieExists = await _context.Movies.AnyAsync(m => m.Id == movieId);
        if (!movieExists)
        {
            return NotFound($"Movie with id {movieId} was not found.");
        }

        var actorExists = await _context.Actors.AnyAsync(a => a.Id == actorId);
        if (!actorExists)
        {
            return NotFound($"Actor with id {actorId} was not found.");
        }

        var alreadyInMovie = await _context.MovieActors
            .AnyAsync(ma => ma.MovieId == movieId && ma.ActorId == actorId);
        if (alreadyInMovie)
        {
            return BadRequest("The actor is already in this movie.");
        }

        var movieActor = new MovieActor
        {
            MovieId = movieId,
            ActorId = actorId,
            Role = role
        };

        _context.MovieActors.Add(movieActor);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
