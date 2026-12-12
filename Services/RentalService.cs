using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public sealed class RentalService : IRentalService
{
    private readonly IGenericRepository<Rental, RentalDbContext> _rentalRepository;
    private readonly IGenericRepository<Customer, RentalDbContext> _customerRepository;
    private readonly IMovieRepository _movieRepository;

    public RentalService(
        IGenericRepository<Rental, RentalDbContext> rentalRepository,
        IGenericRepository<Customer, RentalDbContext> customerRepository,
        IMovieRepository movieRepository)
    {
        _rentalRepository = rentalRepository;
        _customerRepository = customerRepository;
        _movieRepository = movieRepository;
    }

    public async Task<List<Rental>> GetLastRentalsAsync(int customerId, int n, CancellationToken ct = default)
    {
        return await _rentalRepository.Query()
            .AsNoTracking()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentalDate)
            .Take(n)
            .ToListAsync(ct);
    }

    public async Task<List<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top, CancellationToken ct = default)
    {
        var topStats = await _rentalRepository.Query()
            .AsNoTracking()
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(top)
            .ToListAsync(ct);

        var movieIds = topStats.Select(x => x.MovieId).ToList();

        var movieTitles = await _movieRepository.Query()
            .AsNoTracking()
            .Where(m => movieIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name, ct);

        return topStats.Select(s => new MostRentedMovieVm
        {
            MovieId = s.MovieId,
            Title = movieTitles.TryGetValue(s.MovieId, out var title) ? title : $"Film #{s.MovieId}",
            RentalCount = s.Count
        }).ToList();
    }

    public async Task<List<Movie>> GetNeverRentedMoviesAsync(CancellationToken ct = default)
    {
        var rentedMovieIds = await _rentalRepository.Query()
            .AsNoTracking()
            .Select(r => r.MovieId)
            .Distinct()
            .ToListAsync(ct);

        return await _movieRepository.Query()
            .AsNoTracking()
            .Include(m => m.Genre)
            .Where(m => !rentedMovieIds.Contains(m.Id))
            .OrderBy(m => m.Name)
            .ToListAsync(ct);
    }

    public async Task<double> GetAverageRentalsPerCustomerAsync(CancellationToken ct = default)
    {
        var customerCount = await _customerRepository.Query()
            .AsNoTracking()
            .CountAsync(ct);

        if (customerCount == 0)
            return 0.0;

        var rentalCounts = await _customerRepository.Query()
            .AsNoTracking()
            .GroupJoin(
                _rentalRepository.Query(),
                c => c.Id,
                r => r.CustomerId,
                (c, rentals) => rentals.Count())
            .ToListAsync(ct);

        return rentalCounts.Average();
    }

    public async Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId, CancellationToken ct = default)
    {
        var rentals = await _rentalRepository.Query()
            .AsNoTracking()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentalDate)
            .ToListAsync(ct);

        if (rentals.Count == 0)
            return new List<RentalHistoryItemVm>();

        var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();
        var movieTitles = await _movieRepository.Query()
            .AsNoTracking()
            .Where(m => movieIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name, ct);

        return rentals.Select(r => new RentalHistoryItemVm
        {
            RentalId = r.Id,
            MovieId = r.MovieId,
            MovieTitle = movieTitles.TryGetValue(r.MovieId, out var title) ? title : $"Film inconnu (#{r.MovieId})",
            RentalDate = r.RentalDate,
            ReturnDate = r.ReturnDate
        }).ToList();
    }

    public async Task<List<RentalHistoryItemVm>> GetAllRentalHistoryAsync(CancellationToken ct = default)
    {
        var rentals = await _rentalRepository.Query()
            .AsNoTracking()
            .OrderByDescending(r => r.RentalDate)
            .ToListAsync(ct);

        var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();
        var customerIds = rentals.Select(r => r.CustomerId).Distinct().ToList();
        var movieTitles = await _movieRepository.Query()
            .AsNoTracking()
            .Where(m => movieIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name, ct);
        var customers = await _customerRepository.Query()
            .AsNoTracking()
            .Where(c => customerIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.Name, ct);

        return rentals.Select(r => new RentalHistoryItemVm
        {
            RentalId = r.Id,
            MovieId = r.MovieId,
            MovieTitle = movieTitles.TryGetValue(r.MovieId, out var title) ? title : $"Film inconnu (#{r.MovieId})",
            CustomerName = customers.TryGetValue(r.CustomerId, out var customerName) ? customerName : $"Client #{r.CustomerId}",
            RentalDate = r.RentalDate,
            ReturnDate = r.ReturnDate
        }).ToList();
    }

    public async Task<(bool Success, string? ErrorMessage)> RentMovieAsync(int customerId, int movieId, CancellationToken ct = default)
    {
        var movie = await _movieRepository.GetByIdAsync(movieId, ct);
        if (movie == null)
            return (false, "Ce film n'existe pas.");

        if (!movie.IsAvailable)
            return (false, "Ce film est déjà loué.");

        movie.IsAvailable = false;
        _movieRepository.Update(movie);

        try
        {
            await _movieRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return (false, "Ce film vient tout juste d'être loué par un autre utilisateur.");
        }

        try
        {
            var rental = new Rental
            {
                CustomerId = customerId,
                MovieId = movieId,
                RentalDate = DateTime.UtcNow
            };

            await _rentalRepository.AddAsync(rental, ct);
            await _rentalRepository.SaveChangesAsync(ct);
        }
        catch
        {
            movie.IsAvailable = true;
            _movieRepository.Update(movie);
            await _movieRepository.SaveChangesAsync(ct);
            throw;
        }

        return (true, null);
    }

    public async Task<RentalHistoryItemVm?> GetRentalDetailsForCustomerAsync(int rentalId, int customerId, CancellationToken ct = default)
    {
        var rental = await _rentalRepository.Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == rentalId && r.CustomerId == customerId, ct);

        if (rental == null)
            return null;

        var movie = await _movieRepository.GetByIdAsync(rental.MovieId, ct);

        return new RentalHistoryItemVm
        {
            RentalId = rental.Id,
            MovieId = rental.MovieId,
            MovieTitle = movie?.Name ?? $"Film #{rental.MovieId}",
            RentalDate = rental.RentalDate,
            ReturnDate = rental.ReturnDate
        };
    }

    public async Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, CancellationToken ct = default)
    {
        var rental = await _rentalRepository.Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == rentalId, ct);
        if (rental is null)
            return null;

        var movie = await _movieRepository.GetByIdAsync(rental.MovieId, ct);
        var customer = await _customerRepository.GetByIdAsync(rental.CustomerId, ct);

        return new RentalHistoryItemVm
        {
            RentalId = rental.Id,
            MovieId = rental.MovieId,
            MovieTitle = movie?.Name ?? $"Film #{rental.MovieId}",
            CustomerName = customer?.Name ?? $"Client #{rental.CustomerId}",
            RentalDate = rental.RentalDate,
            ReturnDate = rental.ReturnDate
        };
    }

    public async Task<(bool Succeeded, string? Error)> RentAsync(int movieId, int customerId, CancellationToken ct = default)
    {
        var (success, error) = await RentMovieAsync(customerId, movieId, ct);
        return (success, error);
    }

    public async Task<(bool Succeeded, string? Error)> ReturnAsync(int movieId, CancellationToken ct = default)
    {
        var movie = await _movieRepository.GetByIdAsync(movieId, ct);
        if (movie == null)
            return (false, "Film introuvable.");

        var activeRental = await _rentalRepository.Query()
            .Where(r => r.MovieId == movieId && r.ReturnDate == null)
            .OrderByDescending(r => r.RentalDate)
            .FirstOrDefaultAsync(ct);

        if (activeRental != null)
        {
            activeRental.ReturnDate = DateTime.UtcNow;
            _rentalRepository.Update(activeRental);
            await _rentalRepository.SaveChangesAsync(ct);
        }

        movie.IsAvailable = true;
        _movieRepository.Update(movie);
        await _movieRepository.SaveChangesAsync(ct);

        return (true, null);
    }
}
