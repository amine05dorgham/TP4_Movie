using Microsoft.EntityFrameworkCore;
using MovieRental.Models;

namespace MovieRental.Repositories;

public class MovieRepository(IDbContextResolver resolver)
    : GenericRepository<Movie>(resolver), IMovieRepository
{
    public Task<List<Movie>> GetByGenreAsync(int genreId) =>
        Query()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId)
            .OrderBy(m => m.Name)
            .ToListAsync();

    public Task<List<Movie>> GetAvailableAsync() =>
        Query()
            .Include(m => m.Genre)
            .Where(m => m.IsAvailable)
            .OrderBy(m => m.Name)
            .ToListAsync();
}
