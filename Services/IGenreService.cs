using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Services;

public interface IGenreService
{
    Task<List<Genre>> GetGenresAsync(CancellationToken ct = default);
    Task<Genre?> GetGenreWithMoviesAsync(int id, CancellationToken ct = default);
    Task<Genre?> GetGenreAsync(int id, CancellationToken ct = default);
    Task CreateGenreAsync(Genre genre, CancellationToken ct = default);
    Task UpdateGenreAsync(Genre genre, CancellationToken ct = default);
    Task<bool> CanDeleteGenreAsync(int id, CancellationToken ct = default);
    Task DeleteGenreAsync(Genre genre, CancellationToken ct = default);
}
