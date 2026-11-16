using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp.Controllers;

[ApiController]
[Route("api/movies/{movieId:int}/reviews")]
public class ReviewsController(ReviewService reviewService) : ControllerBase
{
    [HttpGet]
    public Task<List<MovieReview>> Get(int movieId, CancellationToken cancellationToken)
        => reviewService.GetByMovieAsync(movieId, cancellationToken);

    [HttpPost]
    public async Task<ActionResult<MovieReview>> Create(
        int movieId,
        MovieReview review,
        CancellationToken cancellationToken)
    {
        review.MovieId = movieId;
        await reviewService.CreateAsync(review, cancellationToken);
        return CreatedAtAction(nameof(Get), new { movieId }, review);
    }
}