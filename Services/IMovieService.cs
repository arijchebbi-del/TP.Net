using AspCoreFirstApp.Models;
using AspCoreFirstApp.ViewModels;

namespace AspCoreFirstApp.Services;

public interface IMovieService
{
    Task<List<Movie>> GetMoviesByGenreNameAsync(string genreName, CancellationToken ct = default);
    Task<List<Movie>> GetAllMoviesSortedAsync(CancellationToken ct = default);
    Task<List<Movie>> GetMoviesByGenreIdAsync(int genreId, CancellationToken ct = default);
    Task<(List<Movie> Items, int TotalCount)> GetAvailableMoviesByGenrePagedAsync(
        int genreId,
        string sortBy = "name",
        int page = 1,
        int pageSize = 10,
        CancellationToken ct = default);
    Task<List<MovieListItemVm>> GetMovieListAsync(CancellationToken ct = default);
    Task<List<GenreMovieCountVm>> GetMovieCountByGenreAsync(CancellationToken ct = default);
    Task<List<MovieListItemVm>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable, CancellationToken ct = default);
    Task<bool> CanDeleteGenreAsync(int genreId, CancellationToken ct = default);
}
