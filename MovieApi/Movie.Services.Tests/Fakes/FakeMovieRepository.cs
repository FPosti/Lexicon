using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Entities;

namespace Movie.Services.Tests.Fakes;

// En lista i minnet fungerar som filmtabell i testerna.
internal sealed class FakeMovieRepository : IMovieRepository
{
    public List<VideoMovie> Movies { get; } = [];

    public Task<VideoMovie?> GetAsync(int id)
    {
        return Task.FromResult(Movies.FirstOrDefault(m => m.Id == id));
    }

    public Task<VideoMovie?> GetWithDetailsAsync(int id)
    {
        return GetAsync(id);
    }

    public Task<bool> AnyAsync(int id)
    {
        return Task.FromResult(Movies.Any(m => m.Id == id));
    }

    public Task<bool> TitleExistsAsync(string title, int? exceptMovieId = null)
    {
        var exists = Movies.Any(m =>
            string.Equals(m.Title, title, StringComparison.OrdinalIgnoreCase) && m.Id != exceptMovieId);
        return Task.FromResult(exists);
    }

    public void Add(VideoMovie movie)
    {
        // Ge den nya filmen ett id, på samma sätt som databasen gör vid en sparning.
        movie.Id = Movies.Count == 0 ? 1 : Movies.Max(m => m.Id) + 1;
        Movies.Add(movie);
    }

    public void Update(VideoMovie movie) => throw new NotSupportedException();

    public void Remove(VideoMovie movie)
    {
        Movies.Remove(movie);
    }

    // Delar upp listan i sidor men stöder inte filtren (genre, år och skådespelare).
    public Task<(IEnumerable<VideoMovie> Items, int TotalItems)> GetAllAsync(MovieQueryParameters parameters)
    {
        var items = Movies.Skip((parameters.Page - 1) * parameters.PageSize).Take(parameters.PageSize);
        return Task.FromResult((items, Movies.Count));
    }

    public Task<List<VideoMovie>> GetOldMoviesWithTooManyReviewsAsync(int lastOldYear, int maxReviews)
        => throw new NotSupportedException();
}
