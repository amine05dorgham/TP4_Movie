using MovieRental.Models;

namespace MovieRental.Repositories;

// Q3 : volontairement indépendant de IGenericRepository<T> (MongoDB, id string,
// pas d'IQueryable EF, pas de suivi de changements ni de SaveChanges).
public interface IReviewRepository
{
    Task<List<Review>> GetAllAsync();
    Task<Review?> GetByIdAsync(string id);
    Task<List<Review>> GetByMovieIdAsync(int movieId);
    Task CreateAsync(Review review);
    Task UpdateAsync(string id, Review review);
    Task DeleteAsync(string id);
}
