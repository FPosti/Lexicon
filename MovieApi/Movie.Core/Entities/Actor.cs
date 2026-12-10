namespace Movie.Core.Entities;

public class Actor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BirthYear { get; set; }

    // N:M via MovieActor.
    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
}
