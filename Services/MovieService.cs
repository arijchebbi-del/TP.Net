using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movieRepository;
    private readonly IGenericRepository<Genre, ApplicationDbContext> _genreRepository;

    public MovieService(IMovieRepository movieRepository, IGenericRepository<Genre, ApplicationDbContext> genreRepository)
    {
        _movieRepository = movieRepository;
        _genreRepository = genreRepository;
    }
    public async Task<List<Movie>> GetMoviesByGenreNameAsync(string genreName, CancellationToken ct = default)
        => await _movieRepository.Query()
            .AsNoTracking()
            .Include(m => m.Genre)
            .Where(m => m.Genre != null && m.Genre.Name == genreName)
            .OrderBy(m => m.Name)
            .ToListAsync(ct);

    public async Task<List<Movie>> GetAllMoviesSortedAsync(CancellationToken ct = default)
        => await _movieRepository.Query()
            .AsNoTracking()
            .Include(m => m.Genre)
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Genre != null ? m.Genre.Name : string.Empty)
            .ToListAsync(ct);

    public async Task<List<Movie>> GetMoviesByGenreIdAsync(int genreId, CancellationToken ct = default)
        => await _movieRepository.Query()
            .AsNoTracking()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId)
            .OrderBy(m => m.Name)
            .ToListAsync(ct);

    public async Task<(List<Movie> Items, int TotalCount)> GetAvailableMoviesByGenrePagedAsync(
        int genreId, string sortBy = "name", int page = 1, int pageSize = 10, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        IQueryable<Movie> query = _movieRepository.Query()
            .AsNoTracking()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId && m.IsAvailable);

        query = sortBy.ToLowerInvariant() switch
        {
            "id" => query.OrderBy(m => m.Id),
            "name_desc" => query.OrderByDescending(m => m.Name),
            _ => query.OrderBy(m => m.Name)
        };

        var totalCount = await query.CountAsync(ct);
        var pagedQuery = query.Skip((page - 1) * pageSize).Take(pageSize);

        var sql = pagedQuery.ToQueryString();
        Console.WriteLine(sql);

        var items = await pagedQuery.ToListAsync(ct);
        return (items, totalCount);
    }
    public async Task<List<MovieListItemVm>> GetMovieListAsync(CancellationToken ct = default)
    {
        return await _movieRepository.Query()
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .Select(m => new MovieListItemVm
            {
                Id = m.Id,
                Name = m.Name,
                GenreName = m.Genre != null ? m.Genre.Name : "Sans genre",
                IsAvailable = m.IsAvailable
            })
            .ToListAsync(ct);
    }

    public async Task<List<GenreMovieCountVm>> GetMovieCountByGenreAsync(CancellationToken ct = default)
    {
        return await _genreRepository.Query()
            .AsNoTracking()
            .GroupJoin(
                _movieRepository.Query(),
                g => g.Id,
                m => m.GenreId,
                (g, movies) => new GenreMovieCountVm
                {
                    GenreId = g.Id,
                    GenreName = g.Name,
                    MovieCount = movies.Count()
                })
            .OrderByDescending(x => x.MovieCount)
            .ThenBy(x => x.GenreName)
            .ToListAsync(ct);
    }

    public async Task<List<MovieListItemVm>> SearchAsync(
        string? keyword, int? genreId, bool onlyAvailable, CancellationToken ct = default)
    {
        IQueryable<Movie> query = _movieRepository.Query().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var normalized = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(normalized));
        }

        if (genreId.HasValue && genreId.Value > 0)
        {
            query = query.Where(m => m.GenreId == genreId.Value);
        }

        if (onlyAvailable)
        {
            query = query.Where(m => m.IsAvailable);
        }

        return await query
            .OrderBy(m => m.Name)
            .Select(m => new MovieListItemVm
            {
                Id = m.Id,
                Name = m.Name,
                GenreName = m.Genre != null ? m.Genre.Name : "Sans genre",
                IsAvailable = m.IsAvailable
            })
            .ToListAsync(ct);
    }

    public async Task<bool> CanDeleteGenreAsync(int genreId, CancellationToken ct = default)
    {
        return !await _movieRepository.Query()
            .AsNoTracking()
            .AnyAsync(m => m.GenreId == genreId, ct);
        
    }
}