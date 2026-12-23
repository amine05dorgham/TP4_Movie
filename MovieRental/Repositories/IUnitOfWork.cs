using MovieRental.Data;

namespace MovieRental.Repositories;

// Q2 : les repositories ne font jamais SaveChanges ; le service décide quand valider.
// Une méthode par base : aucune transaction commune n'existe entre les deux.
public interface IUnitOfWork
{
    Task<int> SaveCatalogAsync();
    Task<int> SaveRentalAsync();
}

public class UnitOfWork(CatalogDbContext catalog, RentalDbContext rental) : IUnitOfWork
{
    public Task<int> SaveCatalogAsync() => catalog.SaveChangesAsync();
    public Task<int> SaveRentalAsync() => rental.SaveChangesAsync();
}
