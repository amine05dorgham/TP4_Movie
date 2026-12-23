using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Models;
using MovieRental.Services;

namespace MovieRental.Controllers;

public class ReviewsController(IReviewService reviews, IMovieService movies) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index() => View(await reviews.GetAllAsync());

    [AllowAnonymous]
    public async Task<IActionResult> ByMovie(int id)
    {
        var movie = await movies.GetWithGenreAsync(id);
        if (movie is null)
            return NotFound();

        ViewBag.MovieName = movie.Name;
        return View("Index", await reviews.GetByMovieIdAsync(id));
    }

    [Authorize]
    public async Task<IActionResult> Create(int? movieId)
    {
        ViewBag.Movies = await movies.GetAllAsync();
        return View(new Review { MovieId = movieId ?? 0 });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Review review)
    {
        await ValidateMovieAsync(review);
        if (!ModelState.IsValid)
        {
            ViewBag.Movies = await movies.GetAllAsync();
            return View(review);
        }

        await reviews.CreateAsync(review);
        return RedirectToAction(nameof(ByMovie), new { id = review.MovieId });
    }

    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(string id)
    {
        var review = await reviews.GetByIdAsync(id);
        if (review is null)
            return NotFound();

        ViewBag.Movies = await movies.GetAllAsync();
        return View(review);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Review review)
    {
        await ValidateMovieAsync(review);
        if (!ModelState.IsValid)
        {
            ViewBag.Movies = await movies.GetAllAsync();
            return View(review);
        }

        return await reviews.UpdateAsync(id, review)
            ? RedirectToAction(nameof(ByMovie), new { id = review.MovieId })
            : NotFound();
    }

    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(string id)
    {
        var review = await reviews.GetByIdAsync(id);
        return review is null ? NotFound() : View(review);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var review = await reviews.GetByIdAsync(id);
        if (review is null)
            return NotFound();

        await reviews.DeleteAsync(id);
        return RedirectToAction(nameof(ByMovie), new { id = review.MovieId });
    }

    private async Task ValidateMovieAsync(Review review)
    {
        if (!await movies.ExistsAsync(review.MovieId))
            ModelState.AddModelError(nameof(review.MovieId), "Le film sélectionné n'existe pas.");
    }
}
