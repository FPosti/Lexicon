using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs;
using Movie.Core.Rules;

namespace Movie.Presentation.Controllers;

/// <summary>
/// Read, create and delete reviews of movies (API version 1).
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IServiceManager _services;

    public ReviewsController(IServiceManager services)
    {
        _services = services;
    }

    /// <summary>
    /// Gets the reviews of a movie, one page at a time.
    /// </summary>
    /// <param name="movieId">The id of the movie.</param>
    /// <param name="paging">The page you want and how many reviews per page.</param>
    /// <returns>One page of reviews and information about the pages.</returns>
    /// <response code="200">Returns the page of reviews.</response>
    /// <response code="400">A value is not valid, for example page=0.</response>
    /// <response code="404">There is no movie with that id.</response>
    [HttpGet("movies/{movieId}/reviews")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviewsForMovie(int movieId, [FromQuery] PagingParameters paging)
    {
        return Ok(await _services.Reviews.GetReviewsForMovieAsync(movieId, paging));
    }

    /// <summary>
    /// Gets one review.
    /// </summary>
    /// <param name="id">The id of the review.</param>
    /// <returns>The review with the given id.</returns>
    /// <response code="200">The review was found.</response>
    /// <response code="404">There is no review with that id.</response>
    [HttpGet("reviews/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReviewDto>> GetReview(int id)
    {
        return Ok(await _services.Reviews.GetReviewAsync(id));
    }

    /// <summary>
    /// Adds a review to a movie.
    /// </summary>
    /// <remarks>
    /// A movie can have at most 10 reviews.
    /// A movie that is older than 20 years can have at most 5.
    /// </remarks>
    /// <param name="movieId">The id of the movie that gets the review.</param>
    /// <param name="dto">The review.</param>
    /// <returns>The review that was created.</returns>
    /// <response code="201">The review was created. The Location header tells where to get it.</response>
    /// <response code="400">A value is not valid, or the movie already has the most reviews it can have.</response>
    /// <response code="401">You are not logged in, or the token has expired.</response>
    /// <response code="404">There is no movie with that id.</response>
    // Filmens id kommer från sökvägen. Recensionens innehåll kommer från JSON-kroppen.
    [HttpPost("movies/{movieId}/reviews")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
    {
        var created = await _services.Reviews.CreateReviewAsync(movieId, dto);
        return CreatedAtAction(nameof(GetReview), new { id = created.Id }, created);
    }

    /// <summary>
    /// Deletes a review.
    /// </summary>
    /// <param name="id">The id of the review to delete.</param>
    /// <response code="204">The review was deleted.</response>
    /// <response code="401">You are not logged in, or the token has expired.</response>
    /// <response code="403">You are logged in, but you are not an administrator.</response>
    /// <response code="404">There is no review with that id.</response>
    [HttpDelete("reviews/{id}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteReview(int id)
    {
        await _services.Reviews.DeleteReviewAsync(id);
        return NoContent();
    }
}
