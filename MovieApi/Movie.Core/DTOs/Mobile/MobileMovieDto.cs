namespace Movie.Core.DTOs.Mobile;

/// <summary>
/// Everything the movie page in the mobile app needs.
/// </summary>
// Allt som mobilappens filmsida behöver, så att det räcker med ett anrop.
public class MobileMovieDto
{
    /// <summary>The id of the movie.</summary>
    public int Id { get; set; }

    /// <summary>The title of the movie.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>The year the movie was released.</summary>
    public int Year { get; set; }

    /// <summary>The name of the genre.</summary>
    public string Genre { get; set; } = string.Empty;

    /// <summary>The name of the director, or null if there is none.</summary>
    public string? Director { get; set; }

    /// <summary>The name of the country, or null if there is none.</summary>
    public string? Country { get; set; }

    /// <summary>The length of the movie in minutes.</summary>
    public int Duration { get; set; }

    /// <summary>A short description of the story.</summary>
    public string Synopsis { get; set; } = string.Empty;

    /// <summary>The language of the movie.</summary>
    public string Language { get; set; } = string.Empty;

    /// <summary>What the movie cost to make.</summary>
    public decimal Budget { get; set; }

    /// <summary>The average of all ratings, rounded to one decimal, or null if there are no reviews.</summary>
    // Null betyder att filmen inte har några recensioner ännu.
    public double? AverageRating { get; set; }

    /// <summary>How many reviews the movie has in total.</summary>
    public int ReviewCount { get; set; }

    /// <summary>The 3 latest reviews, newest first.</summary>
    // Bara de senaste recensionerna. Alla finns på /api/v2/movies/{id}/reviews.
    public List<ReviewDto> LatestReviews { get; set; } = new();

    /// <summary>The actors in the movie.</summary>
    public List<ActorDto> Actors { get; set; } = new();
}
