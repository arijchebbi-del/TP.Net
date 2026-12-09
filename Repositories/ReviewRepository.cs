using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AspCoreFirstApp.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<MovieReview> _reviews;

    public ReviewRepository(IMongoClient mongoClient, IOptions<MongoDbSettings> settings)
    {
        var database = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _reviews = database.GetCollection<MovieReview>(settings.Value.CollectionName);
    }

    public async Task<List<MovieReview>> GetByMovieIdAsync(int movieId, CancellationToken ct = default)
    {
        return await _reviews
            .Find(r => r.MovieId == movieId)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<List<MovieReview>> GetAllAsync(CancellationToken ct = default)
    {
        return await _reviews
            .Find(_ => true)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task AddAsync(MovieReview review, CancellationToken ct = default)
    {
        await _reviews.InsertOneAsync(review, cancellationToken: ct);
    }
}