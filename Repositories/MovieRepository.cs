using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Repositories;

public class MovieRepository : GenericRepository<Movie, ApplicationDbContext>, IMovieRepository
{
    public MovieRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Movie>> GetByGenreAsync(int genreId, CancellationToken ct = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Movie>> GetAvailableAsync(CancellationToken ct = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(m => m.Genre) 
            .Where(m => m.IsAvailable)
            .ToListAsync(ct);
    }
}