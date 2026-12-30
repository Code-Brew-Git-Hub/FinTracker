using FinTracker.Domain.DTOs.Transactions;
using FinTracker.Domain.DTOs.Universal;
using FinTracker.Domain.Models.ModelsToHelp;

namespace FinTracker.Application.Abstractions.Services;

public interface ITransactionService
{
    Task<TransactionDto> GetByIdAsync(Guid id, Guid userId, bool includeDeleted);
    Task<PagedResponse<TransactionDto>> GetFilteredAsync(TransactionFilter filter, Guid userId, bool includeDeleted);
    Task<TransactionDto> CreateAsync(CreateTransactionDto dto, Guid userId);
    Task<TransactionDto> UpdateAsync(Guid id, UpdateTransactionDto dto, Guid userId);
    Task DeleteAsync(Guid id, Guid userId);
    Task BulkUpdateAsync(BulkUpdateDto dto, Guid userId);
    Task SoftDeleteAsync(Guid id, Guid userId);
}
