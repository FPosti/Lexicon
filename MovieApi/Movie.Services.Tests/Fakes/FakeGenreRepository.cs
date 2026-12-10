using Movie.Core.DomainContracts;
using Movie.Core.Entities;

namespace Movie.Services.Tests.Fakes;

internal sealed class FakeGenreRepository : IGenreRepository
{
    public List<Genre> Genres { get; } = [];

    public Task<Genre?> GetAsync(int id)
    {
        return Task.FromResult(Genres.FirstOrDefault(g => g.Id == id));
    }
}
