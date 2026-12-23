using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface IRentalService
{
    Task<OperationResult> RentAsync(int movieId, int customerId);
    Task<RentalHistoryVm?> GetDetailsAsync(int rentalId, int customerId);
    Task<List<RentalHistoryVm>> GetRentalHistoryAsync(int customerId);       // I.6
    Task<List<RentalHistoryVm>> GetLastRentalsAsync(int customerId, int n);  // 9
    Task<List<TopMovieVm>> GetMostRentedMoviesAsync(int top);                // 10
    Task<List<MovieListItemVm>> GetNeverRentedMoviesAsync();                 // 11
    Task<double> GetAverageRentalsPerCustomerAsync();                        // 12
}
