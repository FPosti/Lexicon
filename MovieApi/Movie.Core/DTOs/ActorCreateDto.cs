using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs;

/// <summary>
/// The data you send to create or change an actor.
/// </summary>
public class ActorCreateDto
{
    /// <summary>The name of the actor, at most 100 characters.</summary>
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>The year the actor was born, between 1850 and 2100.</summary>
    [Range(1850, 2100)]
    public int BirthYear { get; set; }
}
