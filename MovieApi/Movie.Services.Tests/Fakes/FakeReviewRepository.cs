using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Entities;

namespace Movie.Services.Tests.Fakes;

internal sealed class FakeReviewRepository : IReviewRepository
{
    public List<Review> Reviews { get; } = [];

    public Task<int> CountForMovieAsync(int movieId)
    {
        return Task.FromResult(Reviews.Count(r => r.MovieId == movieId));
    }

    public Task<Review?> GetAsync(int id)
    {
        return Task.FromResult(Reviews.FirstOrDefault(r => r.Id == id));
    }

    public void Add(Review review)
    {
        review.Id = Reviews.Count == 0 ? 1 : Reviews.Max(r => r.Id) + 1;
        Reviews.Add(review);
    }

    public void Remove(Review review)
    {
        Reviews.Remove(review);
    }

    public Task<ILookup<int, int>> GetRatingsByMovieAsync(IReadOnlyCollection<int> movieIds)
    {
        return Task.FromResult(Reviews
            .Where(r => movieIds.Contains(r.MovieId))
            .ToLookup(r => r.MovieId, r => r.Rating));
    }

    public Task<(IEnumerable<Review> Items, int TotalItems)> GetForMovieAsync(int movieId, PagingParameters paging)
        => throw new NotSupportedException();
}
