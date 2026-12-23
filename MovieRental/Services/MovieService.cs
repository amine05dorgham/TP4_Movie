using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public class MovieService(
    IMovieRepository movies,
    IGenericRepository<Genre> genres,
    IGenericRepository<Rental> rentals,
    IUnitOfWork unitOfWork) : IMovieService
{
    // 1. Films d'un genre choisi par l'utilisateur (par son nom).
    public Task<List<Movie>> GetByGenreNameAsync(string genreName) =>
        movies.Query()
            .Include(m => m.Genre)
            .Where(m => m.Genre!.Name == genreName)
            .OrderBy(m => m.Name)
            .ToListAsync();

    // 2. Tri par nom puis par genre.
    public Task<List<Movie>> GetAllOrderedByNameThenGenreAsync() =>
        movies.Query()
            .Include(m => m.Genre)
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Genre!.Name)
            .ToListAsync();

    // 3. Films par GenreId.
    public Task<List<Movie>> GetByGenreIdAsync(int genreId) =>
        movies.GetByGenreAsync(genreId);

    // 4. Films disponibles d'un genre, triés et paginés.
    public async Task<PagedResult<Movie>> GetAvailableByGenreAsync(
        int genreId, string? sortOrder, int page, int pageSize)
    {
        (page, pageSize) = Normalize(page, pageSize);

        var query = AvailableByGenre(genreId);
        var total = await query.CountAsync();
        var items = await Sort(query, sortOrder)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Movie>(items, page, pageSize, total);
    }

    // Version VOLONTAIREMENT mauvaise : ToList() exécute la requête trop tôt,
    // le filtrage, le tri et la pagination se font ensuite en mémoire.
    public async Task<List<Movie>> GetAvailableByGenreEarlyToListAsync(
        int genreId, int page, int pageSize)
    {
        (page, pageSize) = Normalize(page, pageSize);

        var all = await movies.Query().Include(m => m.Genre).ToListAsync();

        return all
            .Where(m => m.GenreId == genreId && m.IsAvailable)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public SqlViewModel GetAvailableByGenreSql(int genreId, int page, int pageSize)
    {
        (page, pageSize) = Normalize(page, pageSize);

        var deferred = Sort(AvailableByGenre(genreId), "name")
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        // SQL envoyé par la version ci-dessus : seule la partie avant ToList().
        var early = movies.Query().Include(m => m.Genre);

        return new SqlViewModel(deferred.ToQueryString(), early.ToQueryString());
    }

    // 5. Projection : l'entité Movie n'est pas exposée.
    public Task<List<MovieListItemVm>> GetMovieListAsync() =>
        movies.Query()
            .OrderBy(m => m.Name)
            .Select(m => new MovieListItemVm(m.Name, m.Genre!.Name, m.IsAvailable))
            .ToListAsync();

    // 6. Nombre de films par genre, genres vides compris.
    public async Task<List<GenreMovieCountVm>> GetMovieCountByGenreAsync()
    {
        var counts = await movies.Query()
            .GroupBy(m => m.GenreId)
            .Select(g => new { GenreId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.GenreId, x => x.Count);

        var allGenres = await genres.GetAllAsync();

        return allGenres
            .Select(g => new GenreMovieCountVm(g.Id, g.Name, counts.GetValueOrDefault(g.Id)))
            .OrderByDescending(x => x.MovieCount)
            .ThenBy(x => x.GenreName)
            .ToList();
    }

    // 7. Filtres optionnels composés dynamiquement, insensibles à la casse.
    public Task<List<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable) =>
        Filter(keyword, genreId, onlyAvailable)
            .OrderBy(m => m.Name)
            .ToListAsync();

    public async Task<PagedResult<Movie>> SearchPagedAsync(
        string? keyword, int? genreId, bool onlyAvailable,
        string? sortOrder, int page, int pageSize)
    {
        (page, pageSize) = Normalize(page, pageSize);

        var query = Filter(keyword, genreId, onlyAvailable);
        var total = await query.CountAsync();
        var items = await Sort(query, sortOrder)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Movie>(items, page, pageSize, total);
    }

    public Task<Movie?> GetWithGenreAsync(int id) =>
        movies.Query()
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

    public Task<List<Movie>> GetAllAsync() =>
        movies.Query().OrderBy(m => m.Name).ToListAsync();

    public Task<bool> ExistsAsync(int id) => movies.Query().AnyAsync(m => m.Id == id);

    public async Task CreateAsync(MovieFormViewModel form)
    {
        await movies.AddAsync(new Movie
        {
            Name = form.Name,
            GenreId = form.GenreId,
            IsAvailable = true
        });
        await unitOfWork.SaveCatalogAsync();
    }

    public async Task<OperationResult> UpdateAsync(MovieFormViewModel form)
    {
        // On modifie l'entité chargée : IsAvailable et RowVersion sont préservés.
        var movie = await movies.GetByIdAsync(form.Id);
        if (movie is null)
            return new(false, "Film introuvable.");

        movie.Name = form.Name;
        movie.GenreId = form.GenreId;

        try
        {
            await unitOfWork.SaveCatalogAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new(false, "Ce film a été modifié entre-temps. Rechargez la page.");
        }

        return new(true, "Film modifié.");
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var movie = await movies.GetByIdAsync(id);
        if (movie is null)
            return new(false, "Film introuvable.");

        // Pas de clé étrangère entre les bases : on protège l'historique ici.
        if (await rentals.Query().AnyAsync(r => r.MovieId == id))
            return new(false, "Impossible de supprimer un film qui a déjà été loué.");

        movies.Remove(movie);

        try
        {
            await unitOfWork.SaveCatalogAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new(false, "Ce film a été modifié entre-temps. Réessayez.");
        }

        return new(true, "Film supprimé.");
    }

    private IQueryable<Movie> AvailableByGenre(int genreId) =>
        movies.Query()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId && m.IsAvailable);

    private IQueryable<Movie> Filter(string? keyword, int? genreId, bool onlyAvailable)
    {
        IQueryable<Movie> query = movies.Query().Include(m => m.Genre);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(term));
        }

        if (genreId.HasValue)
            query = query.Where(m => m.GenreId == genreId.Value);

        if (onlyAvailable)
            query = query.Where(m => m.IsAvailable);

        return query;
    }

    private static IQueryable<Movie> Sort(IQueryable<Movie> query, string? sortOrder) =>
        sortOrder switch
        {
            "name" => query.OrderBy(m => m.Name).ThenBy(m => m.Id),
            "name_desc" => query.OrderByDescending(m => m.Name).ThenBy(m => m.Id),
            "genre" => query.OrderBy(m => m.Genre!.Name).ThenBy(m => m.Name),
            "genre_desc" => query.OrderByDescending(m => m.Genre!.Name).ThenBy(m => m.Name),
            _ => query.OrderBy(m => m.Id)
        };

    private static (int, int) Normalize(int page, int pageSize) =>
        (Math.Max(1, page), Math.Clamp(pageSize, 1, 50));
}
