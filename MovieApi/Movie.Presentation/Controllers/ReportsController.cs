using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs.Reports;

namespace Movie.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reports")]
// Den gamla adressen utan version finns kvar så att befintliga klienter fortsätter att fungera (v1).
[Route("api/reports")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IServiceManager _services;

    public ReportsController(IServiceManager services)
    {
        _services = services;
    }

    [HttpGet("movies/top5pergenre")]
    public async Task<ActionResult<List<GenreTopMoviesDto>>> GetTop5PerGenre()
        => Ok(await _services.Reports.GetTop5PerGenreAsync());

    [HttpGet("movies/average-ratings")]
    public async Task<ActionResult<List<GenreRatingDto>>> GetAverageRatingPerGenre()
        => Ok(await _services.Reports.GetAverageRatingPerGenreAsync());

    [HttpGet("actors/most-active")]
    public async Task<ActionResult<List<ActorActivityDto>>> GetMostActiveActors()
        => Ok(await _services.Reports.GetMostActiveActorsAsync());

    [HttpGet("movies/with-most-reviews")]
    public async Task<ActionResult<MovieReviewCountDto>> GetMovieWithMostReviews()
        => Ok(await _services.Reports.GetMovieWithMostReviewsAsync());

    [HttpGet("genres/popular")]
    public async Task<ActionResult<List<GenrePopularityDto>>> GetPopularGenres()
        => Ok(await _services.Reports.GetPopularGenresAsync());

    [HttpGet("movies/longest-per-country")]
    public async Task<ActionResult<List<LongestMovieDto>>> GetLongestMoviePerCountry()
        => Ok(await _services.Reports.GetLongestMoviePerCountryAsync());
}
