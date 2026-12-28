using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs.Reports;

namespace Movie.Presentation.Controllers;

/// <summary>
/// Statistics about movies, actors, reviews and genres (API version 1).
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reports")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IServiceManager _services;

    public ReportsController(IServiceManager services)
    {
        _services = services;
    }

    /// <summary>
    /// Gets the five movies with the highest average rating in each genre.
    /// </summary>
    /// <response code="200">Returns one item per genre that has movies, each with up to five movies.</response>
    [HttpGet("movies/top5pergenre")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<GenreTopMoviesDto>>> GetTop5PerGenre()
        => Ok(await _services.Reports.GetTop5PerGenreAsync());

    /// <summary>
    /// Gets the average rating and the number of reviews for each genre.
    /// </summary>
    /// <response code="200">Returns one item per genre that has reviews, highest average rating first.</response>
    [HttpGet("movies/average-ratings")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<GenreRatingDto>>> GetAverageRatingPerGenre()
        => Ok(await _services.Reports.GetAverageRatingPerGenreAsync());

    /// <summary>
    /// Gets the five actors who appear in the most movies.
    /// </summary>
    /// <response code="200">Returns up to five actors, most movies first.</response>
    [HttpGet("actors/most-active")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ActorActivityDto>>> GetMostActiveActors()
        => Ok(await _services.Reports.GetMostActiveActorsAsync());

    /// <summary>
    /// Gets the movie that has the most reviews.
    /// </summary>
    /// <response code="200">Returns the movie and its number of reviews.</response>
    /// <response code="404">There are no movies yet.</response>
    [HttpGet("movies/with-most-reviews")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieReviewCountDto>> GetMovieWithMostReviews()
        => Ok(await _services.Reports.GetMovieWithMostReviewsAsync());

    /// <summary>
    /// Gets the genres, ordered by how many movies they have.
    /// </summary>
    /// <response code="200">Returns one item per genre, most movies first.</response>
    [HttpGet("genres/popular")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<GenrePopularityDto>>> GetPopularGenres()
        => Ok(await _services.Reports.GetPopularGenresAsync());

    /// <summary>
    /// Gets the longest movie from each country.
    /// </summary>
    /// <response code="200">Returns one movie per country. Movies without a country are not included.</response>
    [HttpGet("movies/longest-per-country")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LongestMovieDto>>> GetLongestMoviePerCountry()
        => Ok(await _services.Reports.GetLongestMoviePerCountryAsync());
}
