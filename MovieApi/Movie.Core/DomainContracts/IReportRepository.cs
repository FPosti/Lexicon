using Movie.Core.DTOs.Reports;

namespace Movie.Core.DomainContracts;

public interface IReportRepository
{
    Task<List<GenreTopMoviesDto>> GetTop5PerGenreAsync();
    Task<List<GenreRatingDto>> GetAverageRatingPerGenreAsync();
    Task<List<ActorActivityDto>> GetMostActiveActorsAsync();
    Task<MovieReviewCountDto?> GetMovieWithMostReviewsAsync();
    Task<List<GenrePopularityDto>> GetPopularGenresAsync();
    Task<List<LongestMovieDto>> GetLongestMoviePerCountryAsync();
}
