using Microsoft.EntityFrameworkCore;
using MovieRental.Data;

namespace MovieRental.Repositories;

// Q1 : la solution possède plusieurs DbContext, aucun service "DbContext" n'est enregistré.
// Ce résolveur retrouve le contexte dont le modèle contient l'entité demandée.
public interface IDbContextResolver
{
    DbContext Resolve<T>() where T : class;
}

public class DbContextResolver : IDbContextResolver
{
    private readonly DbContext[] _contexts;

    public DbContextResolver(CatalogDbContext catalog, RentalDbContext rental)
    {
        _contexts = [catalog, rental];
    }

    public DbContext Resolve<T>() where T : class =>
        _contexts.FirstOrDefault(c => c.Model.FindEntityType(typeof(T)) is not null)
        ?? throw new InvalidOperationException(
            $"Aucun DbContext ne contient l'entité {typeof(T).Name}.");
}
