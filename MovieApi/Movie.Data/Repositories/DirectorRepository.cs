using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;

namespace Movie.Data.Repositories;

public class DirectorRepository : IDirectorRepository
{
    private readonly MovieApiContext _context;

    public DirectorRepository(MovieApiContext context)
    {
        _context = context;
    }

    public Task<bool> AnyAsync(int id)
    {
        return _context.Directors.AnyAsync(director => director.Id == id);
    }
}
