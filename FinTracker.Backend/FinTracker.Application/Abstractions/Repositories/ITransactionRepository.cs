using FinTracker.Domain.DTOs.Transactions;
using FinTracker.Domain.Models;
using FinTracker.Domain.Models.ModelsToHelp;

namespace FinTracker.Application.Abstractions.Repositories;

public interface ITransactionRepository : IRepository<Transaction>
{
    Task<Transaction?> GetByIdAsync(Guid id, Guid userId, bool includeDeleted);
    Task<List<Transaction>> GetFilteredAsync(TransactionFilter filter, Guid userId, bool includeDeleted);
    Task<int> GetFilteredCountAsync(TransactionFilter filter, Guid userId, bool includeDeleted);
    Task BulkUpdateAsync(BulkUpdateDto dto, Guid userId);
    Task<List<Transaction>> GetByScopeIdAsync(Guid scopeId, Guid userId);
    void ClearChangeTracker();
}
