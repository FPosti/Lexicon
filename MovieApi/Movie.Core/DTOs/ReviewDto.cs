namespace Movie.Core.DTOs;

/// <summary>
/// A review, as the API returns it.
/// </summary>
public class ReviewDto
{
    /// <summary>The id of the review.</summary>
    public int Id { get; set; }

    /// <summary>The name of the person who wrote the review.</summary>
    public string ReviewerName { get; set; } = string.Empty;

    /// <summary>What the reviewer thinks of the movie.</summary>
    public string Comment { get; set; } = string.Empty;

    /// <summary>The rating, from 1 (worst) to 5 (best).</summary>
    public int Rating { get; set; }
}
