using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Models;
using MovieRental.Services;
using MovieRental.ViewModels;

namespace MovieRental.Controllers;

[Authorize(Roles = Roles.Admin)]
public class StatisticsController(
    IMovieService movies,
    IRentalService rentals,
    ICustomerService customers) : Controller
{
    public async Task<IActionResult> Index(int? customerId)
    {
        var vm = new StatisticsViewModel
        {
            MoviesByGenre = await movies.GetMovieCountByGenreAsync(),
            MostRented = await rentals.GetMostRentedMoviesAsync(5),
            NeverRented = await rentals.GetNeverRentedMoviesAsync(),
            AverageRentalsPerCustomer = await rentals.GetAverageRentalsPerCustomerAsync(),
            Customers = await customers.GetAllAsync(),
            CustomerId = customerId
        };

        if (customerId is int id)
            vm.LastRentals = await rentals.GetLastRentalsAsync(id, 3);

        return View(vm);
    }

    // SQL de la requête n°4 (différée contre ToList trop tôt).
    public IActionResult Sql(int genreId = 1, int page = 2, int pageSize = 2) =>
        View(movies.GetAvailableByGenreSql(genreId, page, pageSize));
}
