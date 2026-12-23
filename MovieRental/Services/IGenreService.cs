using MovieRental.Models;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface IGenreService
{
    Task<List<Genre>> GetAllAsync();
    Task<Genre?> GetByIdAsync(int id);
    Task CreateAsync(string name);
    Task<bool> UpdateAsync(int id, string name);
    Task<bool> CanDeleteGenreAsync(int genreId);
    Task<OperationResult> DeleteAsync(int id);
}
