namespace FinTracker.Application.Abstractions.Repositories;

public interface IRepository<T>
    where T : class
{
    Task<T?> GetByIdAsync(Guid id, Guid userId);
    Task<List<T>> GetAllAsync(Guid userId);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task SaveChangesAsync();
}
