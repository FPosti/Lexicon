using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTOs;

public class MovieCreateDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Range(1888, 2100)]
    public int Year { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "A movie needs at least one genre.")]
    public List<int> GenreIds { get; set; } = new();

    public int? DirectorId { get; set; }
    public int? CountryId { get; set; }

    [Range(1, 600, ErrorMessage = "Duration must be between 1 and 600 minutes.")]
    public int Duration { get; set; }

    [Required]
    [StringLength(1000)]
    public string Synopsis { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Language { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal Budget { get; set; }
}
