using Movie.Core.DomainContracts;

namespace Movie.Services.Tests.Fakes;

// Testerna använder listorna för att kontrollera om ett givet id finns.
internal sealed class FakeDirectorRepository : IDirectorRepository
{
    public List<int> ExistingIds { get; } = [];

    public Task<bool> AnyAsync(int id) => Task.FromResult(ExistingIds.Contains(id));
}

internal sealed class FakeCountryRepository : ICountryRepository
{
    public List<int> ExistingIds { get; } = [];

    public Task<bool> AnyAsync(int id) => Task.FromResult(ExistingIds.Contains(id));
}
