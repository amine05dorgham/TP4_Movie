using MovieRental.Models;

namespace MovieRental.Repositories;

// L'énoncé indique Guid pour genreId ; les clés du TP2/TP3 sont des int.
public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<List<Movie>> GetByGenreAsync(int genreId);
    Task<List<Movie>> GetAvailableAsync();
}
