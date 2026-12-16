using Movie.Core.DTOs;

namespace Movie.Contracts;

public interface IReviewService
{
    Task<PagedResult<ReviewDto>> GetReviewsForMovieAsync(int movieId, PagingParameters paging);
    Task<ReviewDto> GetReviewAsync(int id);
    Task<ReviewDto> CreateReviewAsync(int movieId, ReviewCreateDto dto);
    Task DeleteReviewAsync(int id);

    // Tar bort de äldsta recensionerna på filmer som har blivit "gamla". Returnerar antalet borttagna.
    Task<int> RemoveExcessReviewsFromOldMoviesAsync();
}
