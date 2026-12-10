namespace Movie.Core.DTOs;

public class MovieDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Genre { get; set; } = string.Empty;
    public string? Director { get; set; }
    public string? Country { get; set; }
    public int Duration { get; set; }
}
