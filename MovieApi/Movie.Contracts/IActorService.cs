using Movie.Core.DTOs;

namespace Movie.Contracts;

public interface IActorService
{
    Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging);
    Task<ActorDto> GetActorAsync(int id);
    Task<ActorDto> CreateActorAsync(ActorCreateDto dto);
    Task UpdateActorAsync(int id, ActorCreateDto dto);
    Task AddActorToMovieAsync(int movieId, int actorId, string role);
}
