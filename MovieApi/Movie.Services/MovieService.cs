using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Core.Exceptions;
using Movie.Core.Rules;
using Movie.Services.Mapping;

namespace Movie.Services;

public class MovieService : IMovieService
{
    private readonly IUnitOfWork _uow;

    public MovieService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<PagedResult<MovieDto>> GetMoviesAsync(MovieQueryParameters parameters)
    {
        var (movies, totalItems) = await _uow.Movies.GetAllAsync(parameters);
        return new PagedResult<MovieDto>(movies.Select(m => m.ToMovieDto()), totalItems, parameters);
    }

    public async Task<MovieDto> GetMovieAsync(int id)
    {
        var movie = await GetMovieOrThrowAsync(id);
        return movie.ToMovieDto();
    }

    public async Task<MovieDetailDto> GetMovieDetailsAsync(int id)
    {
        var movie = await GetMovieWithDetailsOrThrowAsync(id);
        return movie.ToMovieDetailDto();
    }

    public Task<MovieDto> CreateMovieAsync(MovieCreateDto dto) =>
        _uow.ExecuteSerializableAsync(async () =>
        {
            var genre = await ValidateReferencesAsync(dto.GenreId, dto.DirectorId, dto.CountryId);
            await EnsureTitleIsUniqueAsync(dto.Title);
            EnsureBudgetAndDocumentaryRules(genre, dto.Budget, actorCount: 0);

            // När reglerna är uppfyllda kan filmen och dess detaljer sparas tillsammans.
            var movie = dto.ToEntity();
            _uow.Movies.Add(movie);
            await _uow.CompleteAsync();

            // Läs tillbaka filmen med genre, regissör och land så att svaret får deras namn.
            var created = await GetMovieOrThrowAsync(movie.Id);
            return created.ToMovieDto();
        });

    public Task UpdateMovieAsync(int id, MovieUpdateDto dto) =>
        _uow.ExecuteSerializableAsync(async () =>
        {
            var movie = await GetMovieWithDetailsOrThrowAsync(id);
            var genre = await ValidateReferencesAsync(dto.GenreId, dto.DirectorId, dto.CountryId);
            await EnsureTitleIsUniqueAsync(dto.Title, id);
            EnsureBudgetAndDocumentaryRules(genre, movie.MovieDetails?.Budget ?? 0, movie.MovieActors.Count);
            EnsureReviewLimitForYearChange(movie, dto.Year);

            movie.Title = dto.Title;
            movie.Year = dto.Year;
            movie.Duration = dto.Duration;
            movie.GenreId = dto.GenreId;
            movie.DirectorId = dto.DirectorId;
            movie.CountryId = dto.CountryId;

            // EF Core följer redan ändringarna på filmen vi läste in.
            await _uow.CompleteAsync();
        });

    public Task<bool> PatchMovieAsync(int id, Func<MoviePatchDto, bool> applyAndValidate) =>
        _uow.ExecuteSerializableAsync(async () =>
        {
            var movie = await GetMovieWithDetailsOrThrowAsync(id);
            // Arbeta med en kopia. Om valideringen misslyckas är filmen fortfarande orörd.
            var dto = movie.ToPatchDto();
            if (!applyAndValidate(dto))
            {
                return false;
            }

            var genre = await ValidateReferencesAsync(dto.GenreId, dto.DirectorId, dto.CountryId);
            await EnsureTitleIsUniqueAsync(dto.Title, id);
            EnsureBudgetAndDocumentaryRules(genre, dto.Details?.Budget ?? 0, movie.MovieActors.Count);
            EnsureReviewLimitForYearChange(movie, dto.Year);

            movie.Title = dto.Title;
            movie.Year = dto.Year;
            movie.Duration = dto.Duration;
            movie.GenreId = dto.GenreId;
            movie.DirectorId = dto.DirectorId;
            movie.CountryId = dto.CountryId;

            // Skapa detaljposten vid behov, till exempel för en film som lades in utan detaljer.
            if (dto.Details is { } details)
            {
                movie.MovieDetails ??= new MovieDetails();
                movie.MovieDetails.Synopsis = details.Synopsis;
                movie.MovieDetails.Language = details.Language;
                movie.MovieDetails.Budget = details.Budget;
            }

            await _uow.CompleteAsync();
            return true;
        });

    public async Task DeleteMovieAsync(int id)
    {
        var movie = await GetMovieOrThrowAsync(id);
        _uow.Movies.Remove(movie);
        await _uow.CompleteAsync();
    }

    private async Task<VideoMovie> GetMovieOrThrowAsync(int id)
    {
        return await _uow.Movies.GetAsync(id)
            ?? throw new NotFoundException($"Movie with id {id} was not found.");
    }

    private async Task<VideoMovie> GetMovieWithDetailsOrThrowAsync(int id)
    {
        return await _uow.Movies.GetWithDetailsAsync(id)
            ?? throw new NotFoundException($"Movie with id {id} was not found.");
    }

    // Kontrollera att angivna id:n finns i databasen. Dokumentärreglerna behöver också genrens namn.
    private async Task<Genre> ValidateReferencesAsync(int genreId, int? directorId, int? countryId)
    {
        var genre = await _uow.Genres.GetAsync(genreId)
            ?? throw new BadRequestException($"Genre with id {genreId} does not exist. A movie must belong to an existing genre.");

        if (directorId.HasValue && !await _uow.Directors.AnyAsync(directorId.Value))
        {
            throw new BadRequestException($"Director with id {directorId} does not exist.");
        }

        if (countryId.HasValue && !await _uow.Countries.AnyAsync(countryId.Value))
        {
            throw new BadRequestException($"Country with id {countryId} does not exist.");
        }

        return genre;
    }

    // Vid en uppdatering jämförs titeln med de andra filmernas titlar.
    private async Task EnsureTitleIsUniqueAsync(string title, int? movieId = null)
    {
        if (await _uow.Movies.TitleExistsAsync(title, movieId))
        {
            throw new ConflictException($"A movie with the title '{title}' already exists.");
        }
    }

    // Om det nya året gör filmen äldre än 20 år behöver den följa den lägre recensionsgränsen.
    private static void EnsureReviewLimitForYearChange(VideoMovie movie, int year)
    {
        if (!MovieRules.IsOld(movie.Year) && MovieRules.IsOld(year) && movie.Reviews.Count > MovieRules.MaxReviewsForOldMovie)
        {
            throw new BadRequestException($"A movie older than {MovieRules.OldMovieAgeInYears} years can have at most {MovieRules.MaxReviewsForOldMovie} reviews.");
        }
    }

    // Budgetregeln gäller alla filmer. Dokumentärer har dessutom gränser för budget och antal skådespelare.
    private static void EnsureBudgetAndDocumentaryRules(Genre genre, decimal budget, int actorCount)
    {
        if (budget < 0)
        {
            throw new BadRequestException("The budget can not be negative.");
        }

        if (!MovieRules.IsDocumentary(genre.Name))
        {
            return;
        }

        if (budget > MovieRules.MaxDocumentaryBudget)
        {
            throw new BadRequestException(
                $"A documentary can not have a budget over {MovieRules.MaxDocumentaryBudget:0}.");
        }

        if (actorCount > MovieRules.MaxActorsInDocumentary)
        {
            throw new BadRequestException(
                $"A documentary can not have more than {MovieRules.MaxActorsInDocumentary} actors.");
        }
    }
}
