using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;

namespace Movie.Data.Repositories;

public class GenreRepository : IGenreRepository
{
    private readonly MovieApiContext _context;

    public GenreRepository(MovieApiContext context)
    {
        _context = context;
    }

    public async Task<Genre?> GetAsync(int id)
    {
        return await _context.Genres.FirstOrDefaultAsync(g => g.Id == id);
    }
}
