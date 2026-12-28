using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs;
using Movie.Core.Rules;

namespace Movie.Presentation.Controllers;

/// <summary>
/// Read, create, change and delete movies (API version 1).
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/movies")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IServiceManager _services;

    public MoviesController(IServiceManager services)
    {
        _services = services;
    }

    /// <summary>
    /// Gets a list of movies, one page at a time.
    /// </summary>
    /// <remarks>
    /// All filters are optional and can be combined.
    /// Genre and actor must match the whole name, but upper and lower case do not matter.
    /// Example: /api/v1/movies?genre=Drama
    /// </remarks>
    /// <param name="parameters">The filters and the page you want.</param>
    /// <returns>One page of movies and information about the pages.</returns>
    /// <response code="200">Returns the page of movies. The list is empty if nothing matches.</response>
    /// <response code="400">A value is not valid, for example page=0.</response>
    // FromQuery läser filter och sidnummer från URL:en, till exempel ?genre=Drama&page=2.
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies([FromQuery] MovieQueryParameters parameters)
    {
        return Ok(await _services.Movies.GetMoviesAsync(parameters));
    }

    /// <summary>
    /// Gets one movie.
    /// </summary>
    /// <remarks>
    /// Returns the short version of the movie.
    /// Use GET /api/v1/movies/{id}/details to also get the synopsis, language, budget, reviews and actors.
    /// </remarks>
    /// <param name="id">The id of the movie, for example 1.</param>
    /// <returns>The movie with the given id.</returns>
    /// <response code="200">The movie was found.</response>
    /// <response code="404">There is no movie with that id.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        return Ok(await _services.Movies.GetMovieAsync(id));
    }

    /// <summary>
    /// Gets one movie with all its details.
    /// </summary>
    /// <param name="id">The id of the movie, for example 1.</param>
    /// <returns>The movie with synopsis, language, budget, reviews and actors.</returns>
    /// <response code="200">The movie was found.</response>
    /// <response code="404">There is no movie with that id.</response>
    // Detaljsvaret innehåller även synopsis, budget, recensioner och skådespelare.
    [HttpGet("{id}/details")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        return Ok(await _services.Movies.GetMovieDetailsAsync(id));
    }

    /// <summary>
    /// Creates a new movie.
    /// </summary>
    /// <remarks>
    /// The title must be unique and the genre must exist.
    /// Director and country are optional, but must exist if you send them.
    /// A documentary can have a budget of at most 1 000 000.
    /// </remarks>
    /// <param name="dto">The new movie.</param>
    /// <returns>The movie that was created.</returns>
    /// <response code="201">The movie was created. The Location header tells where to get it.</response>
    /// <response code="400">A value is missing or not valid, or a business rule was broken.</response>
    /// <response code="401">You are not logged in, or the token has expired.</response>
    /// <response code="403">You are logged in, but you are not an administrator.</response>
    /// <response code="409">A movie with the same title already exists.</response>
    // ApiController kontrollerar fälten i DTO:n innan metoden körs.
    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        var created = await _services.Movies.CreateMovieAsync(dto);
        // Skicka 201 och adressen där klienten kan hämta den nya filmen.
        return CreatedAtAction(nameof(GetMovie), new { id = created.Id }, created);
    }

    /// <summary>
    /// Replaces the basic data of a movie.
    /// </summary>
    /// <remarks>
    /// Changes title, year, genre, director, country and duration.
    /// To change synopsis, language or budget, use PATCH instead.
    /// </remarks>
    /// <param name="id">The id of the movie to change.</param>
    /// <param name="dto">The new values.</param>
    /// <response code="204">The movie was updated.</response>
    /// <response code="400">A value is missing or not valid, or a business rule was broken.</response>
    /// <response code="401">You are not logged in, or the token has expired.</response>
    /// <response code="403">You are logged in, but you are not an administrator.</response>
    /// <response code="404">There is no movie with that id.</response>
    /// <response code="409">Another movie already has that title.</response>
    // PUT uppdaterar filmens grunduppgifter. PATCH kan även ändra detaljerna.
    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        await _services.Movies.UpdateMovieAsync(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Changes selected fields of a movie, including its details.
    /// </summary>
    /// <remarks>
    /// Send a JSON Patch list with the content type application/json-patch+json.
    /// Example that changes the title and the budget:
    /// <code>
    /// [
    ///   { "op": "replace", "path": "/title", "value": "New title" },
    ///   { "op": "replace", "path": "/details/budget", "value": 500000 }
    /// ]
    /// </code>
    /// </remarks>
    /// <param name="id">The id of the movie to change.</param>
    /// <param name="patchDocument">The changes to make.</param>
    /// <response code="204">The movie was updated.</response>
    /// <response code="400">The patch is not valid, or a business rule was broken.</response>
    /// <response code="401">You are not logged in, or the token has expired.</response>
    /// <response code="403">You are logged in, but you are not an administrator.</response>
    /// <response code="404">There is no movie with that id.</response>
    /// <response code="409">Another movie already has that title.</response>
    [HttpPatch("{id}")]
    [Consumes("application/json-patch+json")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PatchMovie(int id, JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        var saved = await _services.Movies.PatchMovieAsync(id, dto =>
        {
            // Tillämpa ändringarna på DTO:n och samla eventuella fel i ModelState.
            var hadDetails = dto.Details is not null;
            patchDocument.ApplyTo(dto, error =>
                ModelState.AddModelError(nameof(MoviePatchDto), error.ErrorMessage));

            if (hadDetails && dto.Details is null)
            {
                ModelState.AddModelError(nameof(MoviePatchDto.Details), "The Details field is required.");
            }

            // Validera hela DTO:n efter att patchen har tillämpats.
            return ModelState.IsValid && TryValidateModel(dto);
        });

        return saved ? NoContent() : ValidationProblem(ModelState);
    }

    /// <summary>
    /// Deletes a movie.
    /// </summary>
    /// <param name="id">The id of the movie to delete.</param>
    /// <response code="204">The movie was deleted.</response>
    /// <response code="401">You are not logged in, or the token has expired.</response>
    /// <response code="403">You are logged in, but you are not an administrator.</response>
    /// <response code="404">There is no movie with that id.</response>
    [HttpDelete("{id}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        await _services.Movies.DeleteMovieAsync(id);
        return NoContent();
    }
}
