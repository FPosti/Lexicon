namespace Movie.Core.DTOs.Reports;

public class MovieRatingDto
{
    public string Genre { get; set; } = string.Empty;
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public double AverageRating { get; set; }
}

public class GenreTopMoviesDto
{
    public string Genre { get; set; } = string.Empty;
    public List<MovieRatingDto> Movies { get; set; } = new();
}

public class GenreRatingDto
{
    public string Genre { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public int NumberOfReviews { get; set; }
}

public class ActorActivityDto
{
    public int ActorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int NumberOfMovies { get; set; }
}

public class MovieReviewCountDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int NumberOfReviews { get; set; }
}

public class GenrePopularityDto
{
    public string Genre { get; set; } = string.Empty;
    public int NumberOfMovies { get; set; }
}

public class LongestMovieDto
{
    public string Country { get; set; } = string.Empty;
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Duration { get; set; }
}
