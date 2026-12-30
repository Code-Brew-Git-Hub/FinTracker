using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinTracker.Data.Repositories;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    public async Task AddAsync(Category entity)
    {
        await context.Categories.AddAsync(entity);
    }

    public void Delete(Category entity)
    {
        context.Categories.Remove(entity);
    }

    public async Task<List<Category>> GetAllAsync(Guid userId)
    {
        return await context.Categories
            .Where(c => c.UserId == userId)
            .ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(Guid id, Guid userId)
    {
        return await context.Categories
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
    }

    public async Task<Category?> GetByNameAsync(string name, Guid userId)
    {
        return await context.Categories
            .FirstOrDefaultAsync(c => c.Name == name && c.UserId == userId);
    }

    public async Task<List<Category>> GetByNamesAsync(IEnumerable<string> names, Guid userId)
    {
        var nameList = names.Distinct().ToList();
        if (nameList.Count == 0)
            return [];

        return await context.Categories
            .Where(c => c.UserId == userId && nameList.Contains(c.Name))
            .ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    public void Update(Category entity)
    {
        context.Categories.Update(entity);
    }
}
