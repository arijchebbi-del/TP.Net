using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;

namespace AspCoreFirstApp.Services;

public sealed class MongoDbSettings
{
    public const string SectionName = "MongoDb";

    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string CollectionName { get; set; } = "reviews";
}

public sealed class ReviewService
{
    private readonly IReviewRepository _reviewRepository;

    public ReviewService(IReviewRepository reviewRepository)
        => _reviewRepository = reviewRepository;

    public Task<List<MovieReview>> GetByMovieAsync(int movieId, CancellationToken cancellationToken)
        => _reviewRepository.GetByMovieIdAsync(movieId, cancellationToken);

    public Task CreateAsync(MovieReview review, CancellationToken cancellationToken)
        => _reviewRepository.AddAsync(review, cancellationToken);

    public async Task<double?> GetAverageRatingAsync(int movieId, CancellationToken cancellationToken)
    {
        var reviews = await _reviewRepository.GetByMovieIdAsync(movieId, cancellationToken);

        return reviews.Count == 0 ? null : reviews.Average(review => review.Rating);
    }
}