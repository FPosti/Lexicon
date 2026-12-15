using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs;

namespace Movie.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/movies")]
// Den gamla adressen utan version finns kvar så att befintliga klienter fortsätter att fungera (v1).
[Route("api/movies")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IServiceManager _services;

    public MoviesController(IServiceManager services)
    {
        _services = services;
    }

    // FromQuery läser filter och sidnummer från URL:en, till exempel ?genre=Drama&page=2.
    [HttpGet]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies([FromQuery] MovieQueryParameters parameters)
    {
        return Ok(await _services.Movies.GetMoviesAsync(parameters));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        return Ok(await _services.Movies.GetMovieAsync(id));
    }

    // Detaljsvaret innehåller även synopsis, budget, recensioner och skådespelare.
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        return Ok(await _services.Movies.GetMovieDetailsAsync(id));
    }

    // ApiController kontrollerar fälten i DTO:n innan metoden körs.
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        var created = await _services.Movies.CreateMovieAsync(dto);
        // Skicka 201 och adressen där klienten kan hämta den nya filmen.
        return CreatedAtAction(nameof(GetMovie), new { id = created.Id }, created);
    }

    // PUT uppdaterar filmens grunduppgifter. PATCH kan även ändra detaljerna.
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        await _services.Movies.UpdateMovieAsync(id, dto);
        return NoContent();
    }

    [HttpPatch("{id}")]
    [Consumes("application/json-patch+json")]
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

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        await _services.Movies.DeleteMovieAsync(id);
        return NoContent();
    }
}
