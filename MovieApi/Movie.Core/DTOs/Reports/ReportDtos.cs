namespace Movie.Core.DTOs.Reports;

/// <summary>
/// A movie and its average rating.
/// </summary>
public class MovieRatingDto
{
    /// <summary>The name of the genre.</summary>
    public string Genre { get; set; } = string.Empty;

    /// <summary>The id of the movie.</summary>
    public int Id { get; set; }

    /// <summary>The title of the movie.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>The average of all ratings, from 1 to 5, or 0 if the movie has no reviews.</summary>
    public double AverageRating { get; set; }
}

/// <summary>
/// A genre and its best-rated movies.
/// </summary>
public class GenreTopMoviesDto
{
    /// <summary>The name of the genre.</summary>
    public string Genre { get; set; } = string.Empty;

    /// <summary>Up to five movies, highest average rating first.</summary>
    public List<MovieRatingDto> Movies { get; set; } = new();
}

/// <summary>
/// The average rating of all movies in a genre.
/// </summary>
public class GenreRatingDto
{
    /// <summary>The name of the genre.</summary>
    public string Genre { get; set; } = string.Empty;

    /// <summary>The average of all ratings in the genre, from 1 to 5.</summary>
    public double AverageRating { get; set; }

    /// <summary>How many reviews the average is based on.</summary>
    public int NumberOfReviews { get; set; }
}

/// <summary>
/// An actor and how many movies the actor is in.
/// </summary>
public class ActorActivityDto
{
    /// <summary>The id of the actor.</summary>
    public int ActorId { get; set; }

    /// <summary>The name of the actor.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>How many movies the actor is in.</summary>
    public int NumberOfMovies { get; set; }
}

/// <summary>
/// A movie and how many reviews it has.
/// </summary>
public class MovieReviewCountDto
{
    /// <summary>The id of the movie.</summary>
    public int Id { get; set; }

    /// <summary>The title of the movie.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>How many reviews the movie has.</summary>
    public int NumberOfReviews { get; set; }
}

/// <summary>
/// A genre and how many movies it has.
/// </summary>
public class GenrePopularityDto
{
    /// <summary>The name of the genre.</summary>
    public string Genre { get; set; } = string.Empty;

    /// <summary>How many movies the genre has.</summary>
    public int NumberOfMovies { get; set; }
}

/// <summary>
/// The longest movie from a country.
/// </summary>
public class LongestMovieDto
{
    /// <summary>The name of the country.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>The id of the movie.</summary>
    public int Id { get; set; }

    /// <summary>The title of the movie.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>The length of the movie in minutes.</summary>
    public int Duration { get; set; }
}
