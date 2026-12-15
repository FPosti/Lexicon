using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs;

namespace Movie.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
// Den gamla adressen utan version finns kvar så att befintliga klienter fortsätter att fungera (v1).
[Route("api")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IServiceManager _services;

    public ReviewsController(IServiceManager services)
    {
        _services = services;
    }

    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviewsForMovie(int movieId, [FromQuery] PagingParameters paging)
    {
        return Ok(await _services.Reviews.GetReviewsForMovieAsync(movieId, paging));
    }

    [HttpGet("reviews/{id}")]
    public async Task<ActionResult<ReviewDto>> GetReview(int id)
    {
        return Ok(await _services.Reviews.GetReviewAsync(id));
    }

    // Filmens id kommer från sökvägen. Recensionens innehåll kommer från JSON-kroppen.
    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
    {
        var created = await _services.Reviews.CreateReviewAsync(movieId, dto);
        return CreatedAtAction(nameof(GetReview), new { id = created.Id }, created);
    }

    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        await _services.Reviews.DeleteReviewAsync(id);
        return NoContent();
    }
}
