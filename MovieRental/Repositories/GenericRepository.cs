using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace MovieRental.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly DbSet<T> Set;

    public GenericRepository(IDbContextResolver resolver)
    {
        Set = resolver.Resolve<T>().Set<T>();
    }

    public Task<List<T>> GetAllAsync() => Set.AsNoTracking().ToListAsync();

    // Entité suivie : utilisable pour une modification.
    public async Task<T?> GetByIdAsync(int id) => await Set.FindAsync(id);

    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
        Set.AsNoTracking().Where(predicate).ToListAsync();

    public IQueryable<T> Query() => Set.AsNoTracking();

    public async Task AddAsync(T entity) => await Set.AddAsync(entity);

    public void Update(T entity) => Set.Update(entity);

    public void Remove(T entity) => Set.Remove(entity);
}
