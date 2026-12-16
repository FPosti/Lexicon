using Movie.Core.DTOs;
using Movie.Core.Entities;

namespace Movie.Core.DomainContracts;

public interface IMovieRepository
{
    Task<(IEnumerable<VideoMovie> Items, int TotalItems)> GetAllAsync(MovieQueryParameters parameters);
    Task<VideoMovie?> GetAsync(int id);
    Task<VideoMovie?> GetWithDetailsAsync(int id);
    Task<bool> AnyAsync(int id);
    void Add(VideoMovie movie);
    void Update(VideoMovie movie);
    void Remove(VideoMovie movie);

    Task<bool> TitleExistsAsync(string title, int? exceptMovieId = null);

    // Används av bakgrundstjänsten som rensar recensioner på gamla filmer.
    Task<List<VideoMovie>> GetOldMoviesWithTooManyReviewsAsync(int lastOldYear, int maxReviews);
}
