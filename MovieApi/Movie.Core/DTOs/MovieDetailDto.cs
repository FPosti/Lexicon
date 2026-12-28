namespace Movie.Core.DTOs;

/// <summary>
/// A movie with all its details, reviews and actors.
/// </summary>
public class MovieDetailDto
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

    /// <summary>The reviews of the movie.</summary>
    public List<ReviewDto> Reviews { get; set; } = new();

    /// <summary>The actors in the movie.</summary>
    public List<ActorDto> Actors { get; set; } = new();
}
