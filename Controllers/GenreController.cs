using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;

namespace AspCoreFirstApp.Controllers;

public class GenreController : Controller
{
    private readonly IGenreService _genreService;
    public GenreController(IGenreService genreService) => _genreService = genreService;

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Index()
        => View(await _genreService.GetGenresAsync());

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var genre = await _genreService.GetGenreWithMoviesAsync(id);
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

        await _genreService.CreateGenreAsync(genre);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var genre = await _genreService.GetGenreAsync(id);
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

        await _genreService.UpdateGenreAsync(genre);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var genre = await _genreService.GetGenreAsync(id);
        return genre is null ? NotFound() : View(genre);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var genre = await _genreService.GetGenreAsync(id);
        if (genre is null)
            return NotFound();

        if (!await _genreService.CanDeleteGenreAsync(id))
        {
            TempData["Error"] = "Impossible de supprimer ce genre tant qu'il est associé à un film.";
            return RedirectToAction(nameof(Index));
        }

        await _genreService.DeleteGenreAsync(genre);
        return RedirectToAction(nameof(Index));
    }
}