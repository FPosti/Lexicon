namespace Movie.Core.Entities;

public class VideoMovie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Duration { get; set; }

    public MovieDetails? MovieDetails { get; set; }
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();

    public int? DirectorId { get; set; }
    public Director? Director { get; set; }

    public int? CountryId { get; set; }
    public Country? Country { get; set; }

    public int GenreId { get; set; }
    public Genre Genre { get; set; } = null!;
}
