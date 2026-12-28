using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs;

/// <summary>
/// The data you send to add an actor to a movie.
/// </summary>
public class MovieActorCreateDto
{
    /// <summary>The id of the actor to add.</summary>
    [Range(1, int.MaxValue)]
    public int ActorId { get; set; }

    /// <summary>The role the actor plays, at most 100 characters.</summary>
    [Required]
    [StringLength(100)]
    public string Role { get; set; } = string.Empty;
}
