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

    public async Task<MovieIndexViewModel> GetMovieIndexAsync(
        string? sortOrder,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);
        var query = _movieRepository.Query().Include(movie => movie.Genre).AsNoTracking();

        IOrderedQueryable<Movie> ordered = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(movie => movie.Name),
            "genre" => query.OrderBy(movie => movie.Genre!.Name),
            "genre_desc" => query.OrderByDescending(movie => movie.Genre!.Name),
            _ => query.OrderBy(movie => movie.Name)
        };

        var totalCount = await query.CountAsync(ct);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);
        var movies = await ordered
            .ThenBy(movie => movie.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new MovieIndexViewModel
        {
            Movies = movies,
            SortOrder = sortOrder,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages,
            TotalCount = totalCount
        };
    }

    public Task<Movie?> GetMovieDetailsAsync(int id, CancellationToken ct = default)
        => _movieRepository.Query()
            .Include(movie => movie.Genre)
            .AsNoTracking()
            .FirstOrDefaultAsync(movie => movie.Id == id, ct);

    public Task<Movie?> GetMovieAsync(int id, CancellationToken ct = default)
        => _movieRepository.GetByIdAsync(id, ct);

    public Task<List<Genre>> GetGenresAsync(CancellationToken ct = default)
        => _genreRepository.Query()
            .AsNoTracking()
            .OrderBy(genre => genre.Name)
            .ToListAsync(ct);

    public Task<bool> GenreExistsAsync(int genreId, CancellationToken ct = default)
        => _genreRepository.Query()
            .AsNoTracking()
            .AnyAsync(genre => genre.Id == genreId, ct);

    public Task<bool> MovieExistsAsync(int movieId, CancellationToken ct = default)
        => _movieRepository.Query()
            .AsNoTracking()
            .AnyAsync(movie => movie.Id == movieId, ct);

    public async Task CreateMovieAsync(Movie movie, CancellationToken ct = default)
    {
        await _movieRepository.AddAsync(movie, ct);
        await _movieRepository.SaveChangesAsync(ct);
    }

    public async Task<bool> UpdateMovieAsync(
        int id,
        string name,
        int genreId,
        CancellationToken ct = default)
    {
        var movie = await _movieRepository.GetByIdAsync(id, ct);
        if (movie is null)
            return false;

        movie.Name = name;
        movie.GenreId = genreId;
        await _movieRepository.SaveChangesAsync(ct);
        return true;
    }

    public async Task DeleteMovieAsync(int id, CancellationToken ct = default)
    {
        var movie = await _movieRepository.GetByIdAsync(id, ct);
        if (movie is null)
            return;

        _movieRepository.Remove(movie);
        await _movieRepository.SaveChangesAsync(ct);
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