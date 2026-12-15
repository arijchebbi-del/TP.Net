using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public sealed class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre, ApplicationDbContext> _genreRepository;
    private readonly IMovieRepository _movieRepository;

    public GenreService(
        IGenericRepository<Genre, ApplicationDbContext> genreRepository,
        IMovieRepository movieRepository)
    {
        _genreRepository = genreRepository;
        _movieRepository = movieRepository;
    }

    public Task<List<Genre>> GetGenresAsync(CancellationToken ct = default)
        => _genreRepository.Query()
            .AsNoTracking()
            .ToListAsync(ct);

    public Task<Genre?> GetGenreWithMoviesAsync(int id, CancellationToken ct = default)
        => _genreRepository.Query()
            .AsNoTracking()
            .Include(genre => genre.Movies)
            .FirstOrDefaultAsync(genre => genre.Id == id, ct);

    public Task<Genre?> GetGenreAsync(int id, CancellationToken ct = default)
        => _genreRepository.GetByIdAsync(id, ct);

    public async Task CreateGenreAsync(Genre genre, CancellationToken ct = default)
    {
        await _genreRepository.AddAsync(genre, ct);
        await _genreRepository.SaveChangesAsync(ct);
    }

    public async Task UpdateGenreAsync(Genre genre, CancellationToken ct = default)
    {
        _genreRepository.Update(genre);
        await _genreRepository.SaveChangesAsync(ct);
    }

    public async Task<bool> CanDeleteGenreAsync(int id, CancellationToken ct = default)
        => !await _movieRepository.Query()
            .AsNoTracking()
            .AnyAsync(movie => movie.GenreId == id, ct);

    public async Task DeleteGenreAsync(Genre genre, CancellationToken ct = default)
    {
        _genreRepository.Remove(genre);
        await _genreRepository.SaveChangesAsync(ct);
    }
}
