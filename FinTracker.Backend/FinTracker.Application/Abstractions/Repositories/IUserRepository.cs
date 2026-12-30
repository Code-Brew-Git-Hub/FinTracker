using FinTracker.Domain.Models;

namespace FinTracker.Application.Abstractions.Repositories;

public interface IUserRepository
{
    Task AddAsync(User user);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByIdAsync(Guid id);
    Task SaveChangesAsync();
}