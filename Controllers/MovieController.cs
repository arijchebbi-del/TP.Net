using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using MongoDB.Driver;

namespace AspCoreFirstApp.Controllers;

public class MovieController : Controller
{
    private const int MaxPageSize = 50;
    private readonly ApplicationDbContext _context;
    private readonly RentalDbContext _rentalContext;
    private readonly IRentalService _rentalService;
    private readonly ReviewService _reviewService;

    public MovieController(
        ApplicationDbContext context,
        RentalDbContext rentalContext,
        IRentalService rentalService,
        ReviewService reviewService)
    {
        _context = context;
        _rentalContext = rentalContext;
        _rentalService = rentalService;
        _reviewService = reviewService;
    }

    private static readonly List<Customer> _customers = new()
    {
        new Customer { Id = 1, Name = "Customer 1" },
        new Customer { Id = 2, Name = "Customer 2" },
        new Customer { Id = 3, Name = "Customer 3" },
    };

    // ---------- INDEX : tri + pagination ----------
    [HttpGet("Movie")]
    [HttpGet("Movie/Index")]
    public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
    {
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _context.Movies.Include(m => m.Genre).AsNoTracking();

        // Liste blanche : seules ces valeurs de sortOrder sont acceptées
        IOrderedQueryable<Movie> ordered = sortOrder switch
        {
            "name_desc"  => query.OrderByDescending(m => m.Name),
            "genre"      => query.OrderBy(m => m.Genre!.Name),
            "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
            _            => query.OrderBy(m => m.Name)
        };

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var movies = await ordered
            .ThenBy(m => m.Id)               // ordre stable entre les pages
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return View(new MovieIndexViewModel
        {
            Movies = movies,
            SortOrder = sortOrder,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages,
            TotalCount = totalCount
        });
    }

    // ---------- DETAILS ----------
    [HttpGet("Movie/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.Genre)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
            return NotFound();

        var customers = await _rentalContext.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        List<MovieReview> reviews = [];
        double? averageRating = null;
        string? reviewError = null;

        try
        {
            reviews = await _reviewService.GetByMovieAsync(id, HttpContext.RequestAborted);
            averageRating = await _reviewService.GetAverageRatingAsync(id, HttpContext.RequestAborted);
        }
        catch (Exception ex) when (ex is MongoException || ex is TimeoutException)
        {
            reviewError = "Les avis sont temporairement indisponibles : MongoDB n'est pas accessible.";
        }

        return View(new MovieDetailsViewModel
        {
            Movie = movie,
            Customers = customers,
            Reviews = reviews,
            AverageRating = averageRating,
            ReviewError = reviewError
        });
    }

    // ---------- LOCATION (2 bases) ----------
    [HttpPost("Movie/Rent/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int id, int customerId)
    {
        var result = await _rentalService.RentAsync(
            id,
            customerId,
            HttpContext.RequestAborted);

        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] =
            result.Succeeded ? "Film loué avec succès." : result.Error;

        return RedirectToAction(nameof(Details), new { id });
    }

    // ---------- AVIS MONGODB ----------
    [HttpPost("Movie/Review")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(ReviewCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "La note doit être comprise entre 1 et 5.";
            return RedirectToAction(nameof(Details), new { id = model.MovieId });
        }

        var movieExists = await _context.Movies
            .AsNoTracking()
            .AnyAsync(m => m.Id == model.MovieId);

        if (!movieExists)
            return NotFound();

        var review = new MovieReview
        {
            MovieId = model.MovieId,
            Rating = model.Rating,
            Comment = model.Comment,
            Tags = model.Tags?
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList() ?? []
        };

        try
        {
            await _reviewService.CreateAsync(review, HttpContext.RequestAborted);
        }
        catch (Exception ex) when (ex is MongoException || ex is TimeoutException)
        {
            TempData["ErrorMessage"] = "L'avis n'a pas pu être enregistré : MongoDB n'est pas accessible.";
            return RedirectToAction(nameof(Details), new { id = model.MovieId });
        }

        TempData["SuccessMessage"] = "Votre avis a été enregistré.";
        return RedirectToAction(nameof(Details), new { id = model.MovieId });
    }

    // ---------- CREATE ----------
    [HttpGet("Movie/Create")]
    public async Task<IActionResult> Create()
    {
        await LoadGenresAsync();
        return View();
    }

    [HttpPost("Movie/Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
    {
        if (!await GenreExistsAsync(movie.GenreId))
            ModelState.AddModelError(nameof(Movie.GenreId), "Genre invalide.");

        if (!ModelState.IsValid)
        {
            await LoadGenresAsync();
            return View(movie);
        }

        movie.IsAvailable = true;
        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // ---------- EDIT ----------
    [HttpGet("Movie/Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
            return NotFound();

        await LoadGenresAsync();
        return View(movie);
    }

    [HttpPost("Movie/Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, IFormCollection _)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
            return NotFound();

        // Met à jour uniquement Name et GenreId (protection contre le sur-postage)
        var updated = await TryUpdateModelAsync(movie, "", m => m.Name, m => m.GenreId);

        if (updated && !await GenreExistsAsync(movie.GenreId))
        {
            ModelState.AddModelError(nameof(Movie.GenreId), "Genre invalide.");
            updated = false;
        }

        if (updated)
        {
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await LoadGenresAsync();
        return View(movie);
    }

    private Task<bool> GenreExistsAsync(int genreId)
        => _context.Genres.AsNoTracking().AnyAsync(g => g.Id == genreId);

    // ---------- DELETE ----------
    [HttpGet("Movie/Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.Genre)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
            return NotFound();

        return View(movie);
    }

    [HttpPost("Movie/Delete/{id:int}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // ---------- Autres actions du TP1 (inchangées) ----------
    [HttpGet("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
    public IActionResult ByRelease(int year, int? month)
    {
        if (month == null)
            return Content($"Movies released in {year}");

        return Content($"Movies released: {month}/{year}");
    }

    [HttpGet("Movie/CustomerDetails/{id:int}")]
    public IActionResult CustomerDetails(int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer == null)
            return Content("Client introuvable");

        return Content(customer.Name ?? string.Empty);
    }

    private async Task LoadGenresAsync()
    {
        var genres = await _context.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync();
        ViewBag.Genres = new SelectList(genres, nameof(Genre.Id), nameof(Genre.Name));
    }
    [HttpPost("Movie/Return/{id:int}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Return(int id)
{
    var result = await _rentalService.ReturnAsync(id, HttpContext.RequestAborted);

    TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] =
        result.Succeeded ? "Le film a été rendu et est de nouveau disponible." : result.Error;

    return RedirectToAction(nameof(Details), new { id });
}
}