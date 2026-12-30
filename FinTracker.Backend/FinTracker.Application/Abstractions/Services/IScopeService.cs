using FinTracker.Domain.DTOs.Scopes;
using FinTracker.Domain.DTOs.Transactions;

namespace FinTracker.Application.Abstractions.Services;

public interface IScopeService
{
    Task<List<ScopeDto>> GetAllAsync(Guid userId);
    Task<ScopeDto> GetByIdAsync(Guid id, Guid userId);
    Task<ScopeDto> CreateAsync(string name, Guid userId);
    Task<ScopeDto> UpdateAsync(Guid id, string name, Guid userId);
    Task DeleteAsync(Guid id, Guid userId);
    Task<List<TransactionDto>> GetTransactionsAsync(Guid scopeId, Guid userId);
}
