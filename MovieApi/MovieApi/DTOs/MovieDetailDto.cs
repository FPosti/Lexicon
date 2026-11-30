namespace MovieApi.DTOs;

public class MovieDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public List<string> Genres { get; set; } = new();
    public string? Director { get; set; }
    public string? Country { get; set; }
    public int Duration { get; set; }

    public string Synopsis { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public decimal Budget { get; set; }

    public List<ReviewDto> Reviews { get; set; } = new();
    public List<ActorDto> Actors { get; set; } = new();
}
