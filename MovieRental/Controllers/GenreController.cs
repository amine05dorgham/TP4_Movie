using Microsoft.AspNetCore.Mvc;
using MovieRental.Models;
using MovieRental.Services;

namespace MovieRental.Controllers;

public class GenreController(IGenreService genres, IMovieService movies) : Controller
{
    public async Task<IActionResult> Index() => View(await genres.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var genre = await genres.GetByIdAsync(id);
        if (genre is null)
            return NotFound();

        ViewBag.Movies = await movies.GetByGenreIdAsync(id); // requête 3
        return View(genre);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid)
            return View(genre);

        await genres.CreateAsync(genre.Name);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var genre = await genres.GetByIdAsync(id);
        return genre is null ? NotFound() : View(genre);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Genre genre)
    {
        if (!ModelState.IsValid)
            return View(genre);

        return await genres.UpdateAsync(id, genre.Name)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    public async Task<IActionResult> Delete(int id)
    {
        var genre = await genres.GetByIdAsync(id);
        if (genre is null)
            return NotFound();

        ViewBag.CanDelete = await genres.CanDeleteGenreAsync(id);
        return View(genre);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await genres.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
