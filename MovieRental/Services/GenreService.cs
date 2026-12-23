using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public class GenreService(
    IGenericRepository<Genre> genres,
    IMovieRepository movies,
    IUnitOfWork unitOfWork) : IGenreService
{
    public Task<List<Genre>> GetAllAsync() =>
        genres.Query().OrderBy(g => g.Name).ToListAsync();

    public Task<Genre?> GetByIdAsync(int id) =>
        genres.Query().FirstOrDefaultAsync(g => g.Id == id);

    public async Task CreateAsync(string name)
    {
        await genres.AddAsync(new Genre { Name = name });
        await unitOfWork.SaveCatalogAsync();
    }

    public async Task<bool> UpdateAsync(int id, string name)
    {
        var genre = await genres.GetByIdAsync(id);
        if (genre is null)
            return false;

        genre.Name = name;
        await unitOfWork.SaveCatalogAsync();
        return true;
    }

    // 8. Vrai uniquement si aucun film n'appartient au genre.
    public async Task<bool> CanDeleteGenreAsync(int genreId) =>
        !await movies.Query().AnyAsync(m => m.GenreId == genreId);

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var genre = await genres.GetByIdAsync(id);
        if (genre is null)
            return new(false, "Genre introuvable.");

        if (!await CanDeleteGenreAsync(id))
            return new(false, "Ce genre contient des films : suppression impossible.");

        genres.Remove(genre);
        await unitOfWork.SaveCatalogAsync();
        return new(true, "Genre supprimé.");
    }
}
