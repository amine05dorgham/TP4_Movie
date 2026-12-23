using MovieRental.Models;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface IMovieService
{
    // I.4
    Task<List<Movie>> GetByGenreNameAsync(string genreName);              // 1
    Task<List<Movie>> GetAllOrderedByNameThenGenreAsync();                // 2
    Task<List<Movie>> GetByGenreIdAsync(int genreId);                     // 3
    Task<PagedResult<Movie>> GetAvailableByGenreAsync(                    // 4
        int genreId, string? sortOrder, int page, int pageSize);
    Task<List<Movie>> GetAvailableByGenreEarlyToListAsync(
        int genreId, int page, int pageSize);
    SqlViewModel GetAvailableByGenreSql(int genreId, int page, int pageSize);

    // I.5
    Task<List<MovieListItemVm>> GetMovieListAsync();                      // 5
    Task<List<GenreMovieCountVm>> GetMovieCountByGenreAsync();            // 6
    Task<List<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable); // 7
    Task<PagedResult<Movie>> SearchPagedAsync(
        string? keyword, int? genreId, bool onlyAvailable,
        string? sortOrder, int page, int pageSize);

    // CRUD
    Task<Movie?> GetWithGenreAsync(int id);
    Task<List<Movie>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
    Task CreateAsync(MovieFormViewModel form);
    Task<OperationResult> UpdateAsync(MovieFormViewModel form);
    Task<OperationResult> DeleteAsync(int id);
}
