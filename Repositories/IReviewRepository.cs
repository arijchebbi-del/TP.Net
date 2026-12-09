using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Repositories;

public interface IReviewRepository
{
    Task<List<MovieReview>> GetByMovieIdAsync(int movieId, CancellationToken ct = default);
    Task AddAsync(MovieReview review, CancellationToken ct = default);
}