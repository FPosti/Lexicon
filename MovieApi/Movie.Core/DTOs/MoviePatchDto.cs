using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs;

// DTO:n visar vilka fält PATCH får ändra, både på filmen och i dess detaljer.
// Attribut som Range och Required kontrolleras efter att patchen har tillämpats.
public class MoviePatchDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Range(1888, 2100)]
    public int Year { get; set; }

    [Range(1, 600)]
    public int Duration { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "GenreId is required.")]
    public int GenreId { get; set; }

    public int? DirectorId { get; set; }
    public int? CountryId { get; set; }

    public MovieDetailsPatchDto? Details { get; set; }
}

public class MovieDetailsPatchDto
{
    [Required]
    [StringLength(1000)]
    public string Synopsis { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Language { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal Budget { get; set; }
}
