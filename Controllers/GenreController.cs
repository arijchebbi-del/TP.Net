using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers;

public class GenreController : Controller
{
    private readonly ApplicationDbContext _db;
    public GenreController(ApplicationDbContext db) => _db = db;

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Index()
        => View(await _db.Genres.AsNoTracking().ToListAsync());

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var genre = await _db.Genres
            .AsNoTracking()
            .Include(g => g.Movies)
            .FirstOrDefaultAsync(g => g.Id == id);
        return genre is null ? NotFound() : View(genre);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create() => View();

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid) return View(genre);

        _db.Genres.Add(genre);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var genre = await _db.Genres.FindAsync(id);
        return genre is null ? NotFound() : View(genre);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Genre genre)
    {
        if (id != genre.Id)
            return BadRequest();
        if (!ModelState.IsValid)
            return View(genre);

        _db.Genres.Update(genre);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var genre = await _db.Genres.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id);
        return genre is null ? NotFound() : View(genre);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var genre = await _db.Genres.FindAsync(id);
        if (genre is null)
            return NotFound();

        if (await _db.Movies.AnyAsync(movie => movie.GenreId == id))
        {
            TempData["Error"] = "Impossible de supprimer ce genre tant qu'il est associé à un film.";
            return RedirectToAction(nameof(Index));
        }

        _db.Genres.Remove(genre);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}