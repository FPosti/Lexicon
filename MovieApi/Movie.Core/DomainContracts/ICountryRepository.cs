namespace Movie.Core.DomainContracts;

public interface ICountryRepository
{
    Task<bool> AnyAsync(int id);
}
