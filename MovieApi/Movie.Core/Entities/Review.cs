using System.ComponentModel.DataAnnotations;

namespace Movie.Core.Entities;

public class Review
{
    public int Id { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; }

    // Foreign key + navigation (many reviews -> one movie)
    public int MovieId { get; set; }
    public VideoMovie Movie { get; set; } = null!;
}