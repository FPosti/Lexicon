using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs;

/// <summary>
/// The data you send to create a review.
/// </summary>
public class ReviewCreateDto
{
    /// <summary>The name of the person who writes the review, at most 50 characters.</summary>
    [Required]
    [StringLength(50)]
    public string ReviewerName { get; set; } = string.Empty;

    /// <summary>What the reviewer thinks of the movie, at most 1000 characters.</summary>
    [Required]
    [StringLength(1000)]
    public string Comment { get; set; } = string.Empty;

    /// <summary>The rating, from 1 (worst) to 5 (best).</summary>
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; }
}
