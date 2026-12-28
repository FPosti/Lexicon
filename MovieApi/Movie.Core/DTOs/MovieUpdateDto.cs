using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs;

/// <summary>
/// The data you send to replace the basic data of a movie.
/// </summary>
public class MovieUpdateDto
{
    /// <summary>The title of the movie. Must be unique, at most 100 characters.</summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    /// <summary>The year the movie was released, between 1888 and 2100.</summary>
    [Range(1888, 2100)]
    public int Year { get; set; }

    /// <summary>The id of an existing genre.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "GenreId is required.")]
    public int GenreId { get; set; }

    /// <summary>The id of an existing director. Optional.</summary>
    public int? DirectorId { get; set; }

    /// <summary>The id of an existing country. Optional.</summary>
    public int? CountryId { get; set; }

    /// <summary>The length of the movie in minutes, between 1 and 600.</summary>
    [Range(1, 600)]
    public int Duration { get; set; }
}
