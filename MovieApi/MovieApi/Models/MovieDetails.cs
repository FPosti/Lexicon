using Microsoft.EntityFrameworkCore;

namespace MovieApi.Models;

public class MovieDetails
{
    public int Id { get; set; }
    public string Synopsis { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;

    [Precision(18, 2)]
    public decimal Budget { get; set; }

    // Foreign key + navigation back to the movie (1:1)
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;
}
