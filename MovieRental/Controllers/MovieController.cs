using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieRental.Models;
using MovieRental.Services;
using MovieRental.ViewModels;

namespace MovieRental.Controllers;

public class MovieController(
    IMovieService movies,
    IGenreService genres,
    IReviewService reviews,
    IRentalService rentals,
    ICustomerService customers) : Controller
{
    // Recherche + tri + pagination
    public async Task<IActionResult> Index(
        string? keyword, int? genreId, bool onlyAvailable,
        string? sortOrder, int page = 1, int pageSize = 5)
    {
        var vm = new MovieIndexViewModel
        {
            Movies = await movies.SearchPagedAsync(
                keyword, genreId, onlyAvailable, sortOrder, page, pageSize),
            Genres = await genres.GetAllAsync(),
            Keyword = keyword,
            GenreId = genreId,
            OnlyAvailable = onlyAvailable,
            SortOrder = sortOrder ?? ""
        };

        return View(vm);
    }

    // Requête 5 : projection
    public async Task<IActionResult> Catalogue() =>
        View(await movies.GetMovieListAsync());

    // Requête 1
    public async Task<IActionResult> ByGenre(string name)
    {
        ViewData["Title"] = $"Films du genre {name}";
        return View("SimpleList", await movies.GetByGenreNameAsync(name ?? ""));
    }

    // Requête 2
    public async Task<IActionResult> Ordered()
    {
        ViewData["Title"] = "Films triés par nom puis genre";
        return View("SimpleList", await movies.GetAllOrderedByNameThenGenreAsync());
    }

    // Requête 4
    public async Task<IActionResult> Available(
        int genreId, string sortOrder = "name", int page = 1, int pageSize = 5)
    {
        ViewData["Title"] = "Films disponibles du genre";
        var result = await movies.GetAvailableByGenreAsync(genreId, sortOrder, page, pageSize);
        return View("SimpleList", result.Items);
    }

    public async Task<IActionResult> Details(int id)
    {
        var movie = await movies.GetWithGenreAsync(id);
        if (movie is null)
            return NotFound();

        ViewBag.Customers = await customers.GetAllAsync();

        return View(new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = await reviews.GetByMovieIdAsync(id),
            AverageRating = await reviews.GetAverageRatingAsync(id),
            NewReview = new Review { MovieId = id }
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int id, int customerId)
    {
        var result = await rentals.RentAsync(id, customerId);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Create()
    {
        await LoadGenresAsync();
        return View(new MovieFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MovieFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            await LoadGenresAsync();
            return View(form);
        }

        await movies.CreateAsync(form);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var movie = await movies.GetWithGenreAsync(id);
        if (movie is null)
            return NotFound();

        await LoadGenresAsync();
        return View(new MovieFormViewModel
        {
            Id = movie.Id,
            Name = movie.Name,
            GenreId = movie.GenreId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MovieFormViewModel form)
    {
        if (id != form.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            var result = await movies.UpdateAsync(form);
            if (result.Success)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", result.Message);
        }

        await LoadGenresAsync();
        return View(form);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var movie = await movies.GetWithGenreAsync(id);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await movies.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int movieId, Review review)
    {
        if (!await movies.ExistsAsync(movieId))
            return NotFound();

        review.MovieId = movieId;

        if (!ModelState.IsValid)
            TempData["Error"] = "Veuillez vérifier les informations de votre avis.";
        else
            await reviews.CreateAsync(review);

        return RedirectToAction(nameof(Details), new { id = movieId });
    }

    private async Task LoadGenresAsync() =>
        ViewBag.Genres = new SelectList(await genres.GetAllAsync(), "Id", "Name");
}
