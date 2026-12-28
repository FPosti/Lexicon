using System.ComponentModel.DataAnnotations;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs;
using Movie.Core.Rules;

namespace Movie.Presentation.Controllers;

/// <summary>
/// Read, create and change actors, and add actors to movies (API version 1).
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/actors")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IServiceManager _services;

    public ActorsController(IServiceManager services)
    {
        _services = services;
    }

    /// <summary>
    /// Gets a list of actors, one page at a time.
    /// </summary>
    /// <param name="paging">The page you want and how many actors per page.</param>
    /// <returns>One page of actors and information about the pages.</returns>
    /// <response code="200">Returns the page of actors.</response>
    /// <response code="400">A value is not valid, for example page=0.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActors([FromQuery] PagingParameters paging)
    {
        return Ok(await _services.Actors.GetActorsAsync(paging));
    }

    /// <summary>
    /// Gets one actor.
    /// </summary>
    /// <param name="id">The id of the actor, for example 1.</param>
    /// <returns>The actor with the given id.</returns>
    /// <response code="200">The actor was found.</response>
    /// <response code="404">There is no actor with that id.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        return Ok(await _services.Actors.GetActorAsync(id));
    }

    /// <summary>
    /// Creates a new actor.
    /// </summary>
    /// <param name="dto">The new actor.</param>
    /// <returns>The actor that was created.</returns>
    /// <response code="201">The actor was created. The Location header tells where to get it.</response>
    /// <response code="400">A value is missing or not valid.</response>
    /// <response code="401">You are not logged in, or the token has expired.</response>
    /// <response code="403">You are logged in, but you are not an administrator.</response>
    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto dto)
    {
        var created = await _services.Actors.CreateActorAsync(dto);
        return CreatedAtAction(nameof(GetActor), new { id = created.Id }, created);
    }

    /// <summary>
    /// Changes the name and birth year of an actor.
    /// </summary>
    /// <param name="id">The id of the actor to change.</param>
    /// <param name="dto">The new values.</param>
    /// <response code="204">The actor was updated.</response>
    /// <response code="400">A value is missing or not valid.</response>
    /// <response code="401">You are not logged in, or the token has expired.</response>
    /// <response code="403">You are logged in, but you are not an administrator.</response>
    /// <response code="404">There is no actor with that id.</response>
    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutActor(int id, ActorCreateDto dto)
    {
        await _services.Actors.UpdateActorAsync(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Adds an actor to a movie. The role is sent in the URL.
    /// </summary>
    /// <remarks>
    /// Example: POST /api/v1/movies/1/actors/2?role=Hero
    /// If you leave out the role, it is saved as "Unknown".
    /// A documentary can have at most 10 actors.
    /// </remarks>
    /// <param name="movieId">The id of the movie.</param>
    /// <param name="actorId">The id of the actor.</param>
    /// <param name="role">The role the actor plays, for example Hero, at most 100 characters.</param>
    /// <response code="204">The actor was added to the movie.</response>
    /// <response code="400">The role is too long, or the movie is a documentary that already has 10 actors.</response>
    /// <response code="401">You are not logged in, or the token has expired.</response>
    /// <response code="403">You are logged in, but you are not an administrator.</response>
    /// <response code="404">The movie or the actor does not exist.</response>
    /// <response code="409">The actor is already in this movie.</response>
    // Skådespelarens id finns i sökvägen och rollen kan skickas som ?role=Hero.
    [HttpPost("/api/v{version:apiVersion}/movies/{movieId}/actors/{actorId}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId, [FromQuery, StringLength(100)] string? role)
    {
        await _services.Actors.AddActorToMovieAsync(movieId, actorId, role ?? "Unknown");
        return NoContent();
    }

    /// <summary>
    /// Adds an actor to a movie. The actor and the role are sent in the body.
    /// </summary>
    /// <remarks>
    /// A documentary can have at most 10 actors.
    /// </remarks>
    /// <param name="movieId">The id of the movie.</param>
    /// <param name="dto">The actor and the role.</param>
    /// <response code="204">The actor was added to the movie.</response>
    /// <response code="400">A value is not valid, or the documentary already has 10 actors.</response>
    /// <response code="401">You are not logged in, or the token has expired.</response>
    /// <response code="403">You are logged in, but you are not an administrator.</response>
    /// <response code="404">The movie or the actor does not exist.</response>
    /// <response code="409">The actor is already in this movie.</response>
    // Samma tjänst används när klienten skickar actorId och role i JSON-kroppen.
    [HttpPost("/api/v{version:apiVersion}/movies/{movieId}/actors")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddActorToMovieWithRole(int movieId, MovieActorCreateDto dto)
    {
        await _services.Actors.AddActorToMovieAsync(movieId, dto.ActorId, dto.Role);
        return NoContent();
    }
}
