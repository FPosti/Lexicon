using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs;

/// <summary>
/// The fields of a movie that PATCH can change.
/// </summary>
// DTO:n visar vilka fält PATCH får ändra, både på filmen och i dess detaljer.
// Attribut som Range och Required kontrolleras efter att patchen har tillämpats.
public class MoviePatchDto
{
    /// <summary>The title of the movie. Must be unique, at most 100 characters.</summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    /// <summary>The year the movie was released, between 1888 and 2100.</summary>
    [Range(1888, 2100)]
    public int Year { get; set; }

    /// <summary>The length of the movie in minutes, between 1 and 600.</summary>
    [Range(1, 600)]
    public int Duration { get; set; }

    /// <summary>The id of an existing genre.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "GenreId is required.")]
    public int GenreId { get; set; }

    /// <summary>The id of an existing director. Optional.</summary>
    public int? DirectorId { get; set; }

    /// <summary>The id of an existing country. Optional.</summary>
    public int? CountryId { get; set; }

    /// <summary>The details of the movie. Use paths like /details/budget to change them.</summary>
    public MovieDetailsPatchDto? Details { get; set; }
}

/// <summary>
/// The details of a movie that PATCH can change.
/// </summary>
public class MovieDetailsPatchDto
{
    /// <summary>A short description of the story, at most 1000 characters.</summary>
    [Required]
    [StringLength(1000)]
    public string Synopsis { get; set; } = string.Empty;

    /// <summary>The language of the movie, for example English. At most 50 characters.</summary>
    [Required]
    [StringLength(50)]
    public string Language { get; set; } = string.Empty;

    /// <summary>What the movie cost to make, from 0 to 1 000 000 000. A documentary can cost at most 1 000 000.</summary>
    [Range(typeof(decimal), "0", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal Budget { get; set; }
}
