namespace Movie.Core.Entities;

// Rollen hör till kopplingen mellan en viss film och en viss skådespelare.
public class MovieActor
{
    public int MovieId { get; set; }
    public VideoMovie Movie { get; set; } = null!;
    public int ActorId { get; set; }
    public Actor Actor { get; set; } = null!;
    public string Role { get; set; } = string.Empty;
}
