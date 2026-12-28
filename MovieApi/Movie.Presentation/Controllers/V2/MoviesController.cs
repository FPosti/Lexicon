using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs;
using Movie.Core.DTOs.Mobile;

namespace Movie.Presentation.Controllers.V2;

/// <summary>
/// Read movies in the mobile app (API version 2).
/// </summary>
// Version 2 är till för mobilappen: små svar och bara läsning av filmer.
// Administration (skapa, ändra och ta bort) finns i version 1.
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/movies")]
[Tags("Mobile Movies")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IServiceManager _services;

    public MoviesController(IServiceManager services)
    {
        _services = services;
    }

    /// <summary>
    /// Gets a list of movies as small cards, one page at a time.
    /// </summary>
    /// <remarks>
    /// Made for the list in the mobile app: each card has only what the list shows, including the average rating.
    /// The filters and the paging work as in version 1.
    /// Example: /api/v2/movies?genre=Drama
    /// </remarks>
    /// <param name="parameters">The filters and the page you want.</param>
    /// <returns>One page of movie cards and information about the pages.</returns>
    /// <response code="200">Returns the page of movie cards. The list is empty if nothing matches.</response>
    /// <response code="400">A value is not valid, for example page=0.</response>
    // Filmlistan som små kort med snittbetyg. Filter och sidnummer fungerar som i v1.
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<MobileMovieCardDto>>> GetMovies([FromQuery] MovieQueryParameters parameters)
    {
        return Ok(await _services.MobileMovies.GetMoviesAsync(parameters));
    }

    /// <summary>
    /// Gets everything the movie page needs in one call.
    /// </summary>
    /// <remarks>
    /// Returns the details, the actors, the average rating, the number of reviews and the 3 latest reviews.
    /// Use GET /api/v2/movies/{movieId}/reviews to get all reviews.
    /// </remarks>
    /// <param name="id">The id of the movie, for example 1.</param>
    /// <returns>The movie with its details, actors, rating and latest reviews.</returns>
    /// <response code="200">The movie was found.</response>
    /// <response code="404">There is no movie with that id.</response>
    // Allt till filmsidan i ett anrop.
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MobileMovieDto>> GetMovie(int id)
    {
        return Ok(await _services.MobileMovies.GetMovieAsync(id));
    }
}
