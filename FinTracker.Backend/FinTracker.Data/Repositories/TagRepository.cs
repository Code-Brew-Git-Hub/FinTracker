using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinTracker.Data.Repositories;

public class TagRepository(AppDbContext context) : ITagRepository
{
    public async Task AddAsync(Tag entity)
    {
        await context.Tags.AddAsync(entity);
    }

    public void Delete(Tag entity)
    {
        context.Tags.Remove(entity);
    }

    public async Task<List<Tag>> GetAllAsync(Guid userId)
    {
        return await context.Tags
            .Where(t => t.UserId == userId)
            .ToListAsync();
    }

    public async Task<Tag?> GetByIdAsync(Guid id, Guid userId)
    {
        return await context.Tags
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }

    public async Task<List<Tag>> GetByNamesAsync(List<string> names, Guid userId)
    {
        return await context.Tags
            .Where(t => t.UserId == userId && names.Contains(t.Name))
            .ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    public void Update(Tag entity)
    {
        context.Tags.Update(entity);
    }
}
