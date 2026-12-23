using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public class RentalService(
    IGenericRepository<Rental> rentals,
    IGenericRepository<Customer> customers,
    IMovieRepository movies,
    IUnitOfWork unitOfWork,
    ILogger<RentalService> logger) : IRentalService
{
    public async Task<OperationResult> RentAsync(int movieId, int customerId)
    {
        if (await customers.GetByIdAsync(customerId) is null)
            return new(false, "Client introuvable.");

        var movie = await movies.GetByIdAsync(movieId);
        if (movie is null)
            return new(false, "Film introuvable.");

        if (!movie.IsAvailable)
            return new(false, "Ce film n'est plus disponible.");

        // 1) Réserver dans le catalogue. RowVersion garantit qu'un seul client réussit.
        movie.IsAvailable = false;
        try
        {
            await unitOfWork.SaveCatalogAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new(false, "Ce film vient d'être loué par un autre utilisateur.");
        }

        // 2) Créer la location dans l'autre base, avec compensation en cas d'échec.
        try
        {
            await rentals.AddAsync(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            });
            await unitOfWork.SaveRentalAsync();
            return new(true, "Location effectuée avec succès.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Échec d'écriture de la location du film {MovieId}", movieId);
            try
            {
                movie.IsAvailable = true;
                await unitOfWork.SaveCatalogAsync();
            }
            catch (Exception compensation)
            {
                logger.LogCritical(compensation,
                    "Compensation impossible : le film {MovieId} reste indisponible", movieId);
                return new(false, "La location a échoué. Contactez l'administrateur.");
            }

            return new(false, "Impossible d'enregistrer la location. Le film reste disponible.");
        }
    }

    public async Task<RentalHistoryVm?> GetDetailsAsync(int rentalId, int customerId)
    {
        // Q11 : la location n'est trouvée que si elle appartient au client demandeur.
        var rental = await rentals.Query()
            .FirstOrDefaultAsync(r => r.Id == rentalId && r.CustomerId == customerId);

        return rental is null ? null : (await WithTitlesAsync([rental]))[0];
    }

    // I.6 : deux requêtes (une par base), jamais une requête par location (N+1).
    public async Task<List<RentalHistoryVm>> GetRentalHistoryAsync(int customerId)
    {
        var list = await rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .ToListAsync();

        return await WithTitlesAsync(list);
    }

    // 9. Les n dernières locations d'un client.
    public async Task<List<RentalHistoryVm>> GetLastRentalsAsync(int customerId, int n)
    {
        var list = await rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .Take(n)
            .ToListAsync();

        return await WithTitlesAsync(list);
    }

    // 10. Films les plus loués.
    public async Task<List<TopMovieVm>> GetMostRentedMoviesAsync(int top)
    {
        var stats = await rentals.Query()
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.MovieId)
            .Take(top)
            .ToListAsync();

        var titles = await GetTitlesAsync(stats.Select(s => s.MovieId).ToList());

        return stats
            .Select(s => new TopMovieVm(TitleOf(titles, s.MovieId), s.Count))
            .ToList();
    }

    // 11. Films jamais loués (deux contextes).
    public async Task<List<MovieListItemVm>> GetNeverRentedMoviesAsync()
    {
        var rentedIds = await rentals.Query()
            .Select(r => r.MovieId)
            .Distinct()
            .ToListAsync();

        return await movies.Query()
            .Where(m => !rentedIds.Contains(m.Id))
            .OrderBy(m => m.Name)
            .Select(m => new MovieListItemVm(m.Name, m.Genre!.Name, m.IsAvailable))
            .ToListAsync();
    }

    // 12. Moyenne par client, clients sans location compris.
    public async Task<double> GetAverageRentalsPerCustomerAsync()
    {
        var counts = await customers.Query()
            .Select(c => c.Rentals.Count())
            .ToListAsync();

        return counts.Count == 0 ? 0 : counts.Average();
    }

    private async Task<List<RentalHistoryVm>> WithTitlesAsync(List<Rental> list)
    {
        var titles = await GetTitlesAsync(list.Select(r => r.MovieId).Distinct().ToList());

        return list
            .Select(r => new RentalHistoryVm(r.Id, TitleOf(titles, r.MovieId), r.RentedAt))
            .ToList();
    }

    private Task<Dictionary<int, string>> GetTitlesAsync(List<int> ids) =>
        movies.Query()
            .Where(m => ids.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

    private static string TitleOf(Dictionary<int, string> titles, int movieId) =>
        titles.GetValueOrDefault(movieId, $"Film supprimé (#{movieId})");
}
