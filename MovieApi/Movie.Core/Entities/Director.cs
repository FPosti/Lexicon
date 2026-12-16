namespace Movie.Core.Entities;

public class Director
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<VideoMovie> Movies { get; set; } = new List<VideoMovie>();
}
