using AspCoreFirstApp.Data;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public sealed class RentalService : IRentalService
{
    private readonly ApplicationDbContext catalog;
    private readonly RentalDbContext rentals;

    public RentalService(ApplicationDbContext catalog, RentalDbContext rentals)
    {
        this.catalog = catalog;
        this.rentals = rentals;
    }

    public async Task<(bool Succeeded, string? Error)> RentAsync(
        int movieId,
        int customerId,
        CancellationToken cancellationToken)
    {
        var movie = await catalog.Movies
            .FirstOrDefaultAsync(m => m.Id == movieId, cancellationToken);

        if (movie is null)
            return (false, "Film introuvable.");

        if (!movie.IsAvailable)
            return (false, "Ce film n'est pas disponible.");

        var customerExists = await rentals.Customers
            .AnyAsync(c => c.Id == customerId, cancellationToken);

        if (!customerExists)
            return (false, "Client introuvable.");

        movie.IsAvailable = false;
        await catalog.SaveChangesAsync(cancellationToken);

        try
        {
            rentals.Rentals.Add(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            });
            await rentals.SaveChangesAsync(cancellationToken);
            return (true, null);
        }
        catch
        {
            movie.IsAvailable = true;
            await catalog.SaveChangesAsync(cancellationToken);
            return (false, "La location n'a pas pu être enregistrée.");
        }
    }

    public async Task<(bool Succeeded, string? Error)> ReturnAsync(
        int movieId,
        CancellationToken cancellationToken = default)
    {
        var movie = await catalog.Movies
            .FirstOrDefaultAsync(m => m.Id == movieId, cancellationToken);

        if (movie is null)
            return (false, "Film introuvable.");

        if (movie.IsAvailable)
            return (false, "Ce film est déjà disponible.");

        movie.IsAvailable = true;
        await catalog.SaveChangesAsync(cancellationToken);

        return (true, null);
    }
}