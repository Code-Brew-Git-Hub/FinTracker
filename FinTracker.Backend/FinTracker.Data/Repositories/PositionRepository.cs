using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FinTracker.Data.Repositories;

public class PositionRepository(AppDbContext context) : IPositionRepository
{
    public async Task AddAsync(Position entity)
    {
        await context.TransactionItems.AddAsync(entity);
    }

    public void Delete(Position entity)
    {
        context.TransactionItems.Remove(entity);
    }

    public async Task<List<Position>> GetAllAsync(Guid userId)
    {
        return await context.TransactionItems
            .Where(ti => ti.Transaction.UserId == userId)
            .ToListAsync();
    }

    public async Task<List<Position>> GetAllByTransactionIdAsync(Guid transactionId)
    {
        return await context.TransactionItems
            .Include(ti => ti.Category)
            .Where(ti => ti.TransactionId == transactionId)
            .ToListAsync();
    }

    public async Task<Position?> GetByIdAsync(Guid id, Guid userId)
    {
        return await context.TransactionItems
            .Where(ti => ti.Id == id && ti.Transaction.UserId == userId)
            .FirstOrDefaultAsync();
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    public void Update(Position entity)
    {
        context.TransactionItems.Update(entity);
    }
}
