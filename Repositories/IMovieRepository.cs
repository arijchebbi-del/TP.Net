using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Repositories;

public interface IMovieRepository : IGenericRepository<Movie, ApplicationDbContext>
{
    Task<IEnumerable<Movie>> GetByGenreAsync(int genreId, CancellationToken ct = default);
    Task<IEnumerable<Movie>> GetAvailableAsync(CancellationToken ct = default);
}