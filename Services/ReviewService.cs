using AspCoreFirstApp.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AspCoreFirstApp.Services;

public sealed class MongoDbSettings
{
    public const string SectionName = "MongoDb";

    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string? CollectionName { get; internal set; }
}

public sealed class ReviewService
{
    private readonly IMongoCollection<MovieReview> reviews;

    public ReviewService(IMongoClient client, IOptions<MongoDbSettings> settings)
    {
        var database = client.GetDatabase(settings.Value.DatabaseName);
        reviews = database.GetCollection<MovieReview>("reviews");
    }

    public Task<List<MovieReview>> GetByMovieAsync(int movieId, CancellationToken cancellationToken)
        => reviews.Find(review => review.MovieId == movieId)
            .SortByDescending(review => review.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task CreateAsync(MovieReview review, CancellationToken cancellationToken)
        => reviews.InsertOneAsync(review, cancellationToken: cancellationToken);

    public async Task<double?> GetAverageRatingAsync(int movieId, CancellationToken cancellationToken)
    {
        var ratings = await reviews.Find(review => review.MovieId == movieId)
            .Project(review => (int?)review.Rating)
            .ToListAsync(cancellationToken);

        return ratings.Count == 0 ? null : ratings.Average();
    }
}