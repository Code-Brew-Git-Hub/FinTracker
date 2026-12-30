using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinTracker.Data.Repositories;

public class ScopeRepository(AppDbContext context) : IScopeRepository
{
    public async Task AddAsync(Scope entity)
    {
        await context.Scopes.AddAsync(entity);
    }

    public void Delete(Scope entity)
    {
        context.Scopes.Remove(entity);
    }

    public async Task<List<Scope>> GetAllAsync(Guid userId)
    {
        return await context.Scopes
            .Where(s => s.UserId == userId)
            .ToListAsync();
    }

    public async Task<Scope?> GetByIdAsync(Guid id, Guid userId)
    {
        return await context.Scopes
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
    }

    public async Task<Scope?> GetByNameAsync(string name, Guid userId)
    {
        return await context.Scopes
            .FirstOrDefaultAsync(s => s.Name == name && s.UserId == userId);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    public void Update(Scope entity)
    {
        context.Scopes.Update(entity);
    }
}
