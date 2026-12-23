using System.Linq.Expressions;

namespace MovieRental.Repositories;

public interface IGenericRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);

    // Point de départ des requêtes LINQ composées dans les services (lecture seule).
    IQueryable<T> Query();

    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}
