using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;
using Movie.Core.DTOs;
using Movie.Data.Extensions;

namespace Movie.Data.Repositories;

public class ReviewRepository : RepositoryBase<Review>, IReviewRepository
{
    public ReviewRepository(MovieApiContext context) : base(context)
    {
    }

    public async Task<(IEnumerable<Review> Items, int TotalItems)> GetForMovieAsync(int movieId, PagingParameters paging)
    {
        return await Context.Reviews
            .Where(r => r.MovieId == movieId)
            .OrderBy(r => r.Id)
            .ToPageAsync(paging);
    }

    public Task<Review?> GetAsync(int id)
    {
        return Context.Reviews.FirstOrDefaultAsync(review => review.Id == id);
    }

    public async Task<int> CountForMovieAsync(int movieId)
    {
        return await Context.Reviews.CountAsync(r => r.MovieId == movieId);
    }
}
