namespace Movie.Core.DTOs;

/// <summary>
/// An actor, as the API returns it.
/// </summary>
public class ActorDto
{
    /// <summary>The id of the actor.</summary>
    public int Id { get; set; }

    /// <summary>The name of the actor.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The year the actor was born.</summary>
    public int BirthYear { get; set; }
}
