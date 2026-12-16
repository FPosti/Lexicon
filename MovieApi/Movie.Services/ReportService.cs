using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Reports;
using Movie.Core.Exceptions;

namespace Movie.Services;

// Rapportfrågorna ger färdiga DTO:er som tjänsten lämnar vidare till controllern.
public class ReportService : IReportService
{
    private readonly IUnitOfWork _uow;

    public ReportService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<List<GenreTopMoviesDto>> GetTop5PerGenreAsync() => _uow.Reports.GetTop5PerGenreAsync();

    public Task<List<GenreRatingDto>> GetAverageRatingPerGenreAsync() => _uow.Reports.GetAverageRatingPerGenreAsync();

    public Task<List<ActorActivityDto>> GetMostActiveActorsAsync() => _uow.Reports.GetMostActiveActorsAsync();

    public async Task<MovieReviewCountDto> GetMovieWithMostReviewsAsync()
    {
        return await _uow.Reports.GetMovieWithMostReviewsAsync()
            ?? throw new NotFoundException("There are no movies yet.");
    }

    public Task<List<GenrePopularityDto>> GetPopularGenresAsync() => _uow.Reports.GetPopularGenresAsync();

    public Task<List<LongestMovieDto>> GetLongestMoviePerCountryAsync() => _uow.Reports.GetLongestMoviePerCountryAsync();
}
