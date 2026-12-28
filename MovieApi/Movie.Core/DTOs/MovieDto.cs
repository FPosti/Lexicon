namespace Movie.Core.DTOs;

/// <summary>
/// The short version of a movie, as the API returns it.
/// </summary>
public class MovieDto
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
}
