using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers;

[Route("api")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly MovieApiContext _context;

    public ReviewsController(MovieApiContext context)
    {
        _context = context;
    }

    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviewsForMovie(int movieId)
    {
        var movieExists = await _context.Movies.AnyAsync(m => m.Id == movieId);
        if (!movieExists)
        {
            return NotFound($"Movie with id {movieId} was not found.");
        }

        var reviews = await _context.Reviews
            .Where(r => r.MovieId == movieId)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            })
            .ToListAsync();

        return Ok(reviews);
    }

    [HttpGet("reviews/{id}")]
    public async Task<ActionResult<ReviewDto>> GetReview(int id)
    {
        var review = await _context.Reviews
            .Where(r => r.Id == id)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            })
            .FirstOrDefaultAsync();

        if (review == null)
        {
            return NotFound();
        }

        return Ok(review);
    }

    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
    {
        var movieExists = await _context.Movies.AnyAsync(m => m.Id == movieId);
        if (!movieExists)
        {
            return NotFound($"Movie with id {movieId} was not found.");
        }

        var review = new Review
        {
            ReviewerName = dto.ReviewerName,
            Comment = dto.Comment,
            Rating = dto.Rating,
            MovieId = movieId
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        var result = new ReviewDto
        {
            Id = review.Id,
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating
        };

        return CreatedAtAction(nameof(GetReview), new { id = review.Id }, result);
    }

    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
