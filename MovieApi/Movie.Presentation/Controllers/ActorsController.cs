using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs;

namespace Movie.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/actors")]
// Den gamla adressen utan version finns kvar så att befintliga klienter fortsätter att fungera (v1).
[Route("api/actors")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IServiceManager _services;

    public ActorsController(IServiceManager services)
    {
        _services = services;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActors([FromQuery] PagingParameters paging)
    {
        return Ok(await _services.Actors.GetActorsAsync(paging));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        return Ok(await _services.Actors.GetActorAsync(id));
    }
    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto dto)
    {
        var created = await _services.Actors.CreateActorAsync(dto);
        return CreatedAtAction(nameof(GetActor), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, ActorCreateDto dto)
    {
        await _services.Actors.UpdateActorAsync(id, dto);
        return NoContent();
    }

    // Skådespelarens id finns i sökvägen och rollen kan skickas som ?role=Hero.
    [HttpPost("/api/v{version:apiVersion}/movies/{movieId}/actors/{actorId}")]
    [HttpPost("/api/movies/{movieId}/actors/{actorId}")]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId, [FromQuery] string? role)
    {
        await _services.Actors.AddActorToMovieAsync(movieId, actorId, role ?? "Unknown");
        return NoContent();
    }

    // Samma tjänst används när klienten skickar actorId och role i JSON-kroppen.
    [HttpPost("/api/v{version:apiVersion}/movies/{movieId}/actors")]
    [HttpPost("/api/movies/{movieId}/actors")]
    public async Task<IActionResult> AddActorToMovieWithRole(int movieId, MovieActorCreateDto dto)
    {
        await _services.Actors.AddActorToMovieAsync(movieId, dto.ActorId, dto.Role);
        return NoContent();
    }
}
