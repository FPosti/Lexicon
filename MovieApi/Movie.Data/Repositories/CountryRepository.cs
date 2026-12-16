using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;

namespace Movie.Data.Repositories;

public class CountryRepository : ICountryRepository
{
    private readonly MovieApiContext _context;

    public CountryRepository(MovieApiContext context)
    {
        _context = context;
    }

    public Task<bool> AnyAsync(int id)
    {
        return _context.Countries.AnyAsync(country => country.Id == id);
    }
}
