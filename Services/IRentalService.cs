using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.ViewModels;

namespace AspCoreFirstApp.Services;

public interface IRentalService
{
    Task<List<Rental>> GetLastRentalsAsync(int customerId, int n, CancellationToken ct = default);
    Task<List<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top, CancellationToken ct = default);
    Task<List<Movie>> GetNeverRentedMoviesAsync(CancellationToken ct = default);
    Task<double> GetAverageRentalsPerCustomerAsync(CancellationToken ct = default);
    Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId, CancellationToken ct = default);
    Task<List<RentalHistoryItemVm>> GetAllRentalHistoryAsync(CancellationToken ct = default);
    Task<(bool Success, string? ErrorMessage)> RentMovieAsync(int customerId, int movieId, CancellationToken ct = default);
    Task<RentalHistoryItemVm?> GetRentalDetailsForCustomerAsync(int rentalId, int customerId, CancellationToken ct = default);
    Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, CancellationToken ct = default);

    Task<(bool Succeeded, string? Error)> RentAsync(int movieId, int customerId, CancellationToken ct = default);
    Task<(bool Succeeded, string? Error)> ReturnAsync(int movieId, CancellationToken ct = default);
    }