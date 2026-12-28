using Movie.Core.DTOs;
using Movie.Core.Entities;

namespace Movie.Core.DomainContracts;

public interface IReviewRepository
{
    Task<(IEnumerable<Review> Items, int TotalItems)> GetForMovieAsync(int movieId, PagingParameters paging);
    Task<Review?> GetAsync(int id);
    void Add(Review review);
    void Remove(Review review);

    Task<int> CountForMovieAsync(int movieId);

    // Betygen grupperade per film. En film utan recensioner ger en tom grupp.
    Task<ILookup<int, int>> GetRatingsByMovieAsync(IReadOnlyCollection<int> movieIds);
}
