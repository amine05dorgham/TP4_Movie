using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Models;
using MovieRental.Services;
using MovieRental.ViewModels;

namespace MovieRental.Controllers;

[Authorize]
public class RentalController(
    IRentalService rentals,
    ICustomerAccountService customerAccounts,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpPost("Rental/Louer/{movieId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var user = await GetCurrentUserAsync();
        if (user is null)
            return Challenge();

        // Crée le Customer s'il manque (Q8).
        var customerId = await customerAccounts.EnsureCustomerAsync(user);

        var result = await rentals.RentAsync(movieId, customerId);
        TempData[result.Success ? "Success" : "Error"] = result.Message;

        return result.Success
            ? RedirectToAction(nameof(MesLocations))
            : RedirectToAction("Details", "Movie", new { id = movieId });
    }

    public async Task<IActionResult> MesLocations()
    {
        var user = await GetCurrentUserAsync();
        if (user is null)
            return Challenge();

        var history = user.CustomerId is int customerId
            ? await rentals.GetRentalHistoryAsync(customerId)
            : new List<RentalHistoryVm>();

        return View(history);
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await GetCurrentUserAsync();
        if (user is null)
            return Challenge();

        if (user.CustomerId is not int customerId)
            return NotFound();

        // 404 (et non 403) : on ne révèle pas l'existence des locations d'autrui.
        var rental = await rentals.GetDetailsAsync(id, customerId);
        return rental is null ? NotFound() : View(rental);
    }

    private async Task<ApplicationUser?> GetCurrentUserAsync()
    {
        var userId = userManager.GetUserId(User);
        return userId is null ? null : await userManager.FindByIdAsync(userId);
    }
}
