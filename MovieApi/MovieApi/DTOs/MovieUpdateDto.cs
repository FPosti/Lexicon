using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTOs;

public class MovieUpdateDto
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

    [Range(1, 600)]
    public int Duration { get; set; }
}
