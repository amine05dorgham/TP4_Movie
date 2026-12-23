using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Models;
using MovieRental.Services;

namespace MovieRental.Controllers;

public class GenreController(IGenreService genres, IMovieService movies) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index() => View(await genres.GetAllAsync());

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var genre = await genres.GetByIdAsync(id);
        if (genre is null)
            return NotFound();

        ViewBag.Movies = await movies.GetByGenreIdAsync(id); // requête 3
        return View(genre);
    }

    [Authorize(Roles = Roles.Admin)]
    public IActionResult Create() => View();

    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid)
            return View(genre);

        await genres.CreateAsync(genre.Name);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(int id)
    {
        var genre = await genres.GetByIdAsync(id);
        return genre is null ? NotFound() : View(genre);
    }

    [Authorize(Roles = Roles.Admin)]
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

    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var genre = await genres.GetByIdAsync(id);
        if (genre is null)
            return NotFound();

        ViewBag.CanDelete = await genres.CanDeleteGenreAsync(id);
        return View(genre);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await genres.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
