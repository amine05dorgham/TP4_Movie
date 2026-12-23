using MovieRental.Models;

namespace MovieRental.Services;

public interface IReviewService
{
    Task<List<Review>> GetAllAsync();
    Task<Review?> GetByIdAsync(string id);
    Task<List<Review>> GetByMovieIdAsync(int movieId);
    Task<double> GetAverageRatingAsync(int movieId);
    Task CreateAsync(Review review);
    Task<bool> UpdateAsync(string id, Review review);
    Task DeleteAsync(string id);
}
