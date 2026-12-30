using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinTracker.Data.Repositories;

public class LinkRepository(AppDbContext context) : ILinkRepository
{
    public async Task AddAsync(TransactionLink entity)
    {
        await context.AddAsync(entity);
    }

    public void Delete(TransactionLink entity)
    {
        context.TransactionLinks.Remove(entity);
    }

    public async Task<List<TransactionLink>> GetAllAsync(Guid userId)
    {
        return await context.TransactionLinks
            .Where(tl => tl.UserId == userId)
            .ToListAsync();
    }

    public async Task<TransactionLink?> GetByIdAsync(Guid id, Guid userId)
    {
        return await context.TransactionLinks
            .FirstOrDefaultAsync(tl => tl.Id == id && tl.UserId == userId);
    }

    public async Task<TransactionLink?> GetByIdWithEntriesAsync(Guid id, Guid userId)
    {
        return await context.TransactionLinks
            .Include(tl => tl.Entries)
                .ThenInclude(e => e.Transaction)
            .FirstOrDefaultAsync(tl => tl.Id == id && tl.UserId == userId);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    public void Update(TransactionLink entity)
    {
        context.TransactionLinks.Update(entity);
    }
}
