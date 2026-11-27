namespace MovieApi.DTOs;

public class MovieWithActorsDto : MovieDto
{
    public List<ActorDto> Actors { get; set; } = new();
}
