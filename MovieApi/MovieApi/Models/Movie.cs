namespace MovieApi.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Duration { get; set; }

    // 1:1 - a movie has (at most) one MovieDetails

    public MovieDetails? MovieDetails { get; set; }
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    // N:M via MovieActor, which stores the role.
    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();

    public int? DirectorId { get; set; }
    public Director? Director { get; set; }
    public int? CountryId { get; set; }
    public Country? Country { get; set; }

    public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
}
