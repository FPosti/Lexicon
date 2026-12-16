using Movie.Core.Entities;

namespace Movie.Core.DomainContracts;

public interface IGenreRepository
{
    Task<Genre?> GetAsync(int id);
}
