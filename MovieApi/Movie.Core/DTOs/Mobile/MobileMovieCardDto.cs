namespace Movie.Core.DTOs.Mobile;

/// <summary>
/// A small movie card for the list in the mobile app.
/// </summary>
// Ett litet filmkort till mobilappens lista. Bara det som syns i listan skickas.
public class MobileMovieCardDto
{
    /// <summary>The id of the movie.</summary>
    public int Id { get; set; }

    /// <summary>The title of the movie.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>The year the movie was released.</summary>
    public int Year { get; set; }

    /// <summary>The name of the genre.</summary>
    public string Genre { get; set; } = string.Empty;

    /// <summary>The average of all ratings, rounded to one decimal, or null if there are no reviews.</summary>
    // Null betyder att filmen inte har några recensioner ännu.
    public double? AverageRating { get; set; }

    /// <summary>How many reviews the movie has in total.</summary>
    public int ReviewCount { get; set; }
}
