namespace MovieApi.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int Duration { get; set; }

    // 1:1 - a movie has (at most) one MovieDetails

    public MovieDetails? MovieDetails { get; set; }
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    // N:M - a movie has many actors (and an actor has many movies)
    public ICollection<Actor> Actors { get; set; } = new List<Actor>();
}