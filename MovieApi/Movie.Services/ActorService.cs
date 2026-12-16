using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Core.Exceptions;
using Movie.Core.Rules;
using Movie.Services.Mapping;

namespace Movie.Services;

public class ActorService : IActorService
{
    private readonly IUnitOfWork _uow;

    public ActorService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging)
    {
        var (actors, totalItems) = await _uow.Actors.GetAllAsync(paging);
        return new PagedResult<ActorDto>(actors.Select(a => a.ToActorDto()), totalItems, paging);
    }

    public async Task<ActorDto> GetActorAsync(int id)
    {
        var actor = await GetActorOrThrowAsync(id);
        return actor.ToActorDto();
    }

    public async Task<ActorDto> CreateActorAsync(ActorCreateDto dto)
    {
        var actor = dto.ToEntity();
        _uow.Actors.Add(actor);
        await _uow.CompleteAsync();
        return actor.ToActorDto();
    }

    public async Task UpdateActorAsync(int id, ActorCreateDto dto)
    {
        var actor = await GetActorOrThrowAsync(id);
        actor.Name = dto.Name;
        actor.BirthYear = dto.BirthYear;
        await _uow.CompleteAsync();
    }

    public Task AddActorToMovieAsync(int movieId, int actorId, string role) =>
        _uow.ExecuteSerializableAsync(async () =>
        {
            var movie = await _uow.Movies.GetAsync(movieId)
                ?? throw new NotFoundException($"Movie with id {movieId} was not found.");

            if (!await _uow.Actors.AnyAsync(actorId))
            {
                throw new NotFoundException($"Actor with id {actorId} was not found.");
            }

            if (await _uow.Actors.IsInMovieAsync(movieId, actorId))
            {
                throw new ConflictException("The actor is already in this movie.");
            }

            // Kontrollera dokumentärens gräns innan skådespelaren läggs till.
            if (MovieRules.IsDocumentary(movie.Genre.Name) &&
                await _uow.Actors.CountInMovieAsync(movieId) >= MovieRules.MaxActorsInDocumentary)
            {
                throw new BadRequestException(
                    $"A documentary can not have more than {MovieRules.MaxActorsInDocumentary} actors.");
            }

            _uow.Actors.AddToMovie(new MovieActor { MovieId = movieId, ActorId = actorId, Role = role });
            await _uow.CompleteAsync();
        });
    private async Task<Actor> GetActorOrThrowAsync(int id)
    {
        return await _uow.Actors.GetAsync(id)
            ?? throw new NotFoundException($"Actor with id {id} was not found.");
    }
}
