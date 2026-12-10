using Movie.Core.DTOs.Reports;

namespace Movie.Contracts;

public interface IReportService
{
    Task<List<GenreTopMoviesDto>> GetTop5PerGenreAsync();
    Task<List<GenreRatingDto>> GetAverageRatingPerGenreAsync();
    Task<List<ActorActivityDto>> GetMostActiveActorsAsync();
    Task<MovieReviewCountDto> GetMovieWithMostReviewsAsync();
    Task<List<GenrePopularityDto>> GetPopularGenresAsync();
    Task<List<LongestMovieDto>> GetLongestMoviePerCountryAsync();
}
