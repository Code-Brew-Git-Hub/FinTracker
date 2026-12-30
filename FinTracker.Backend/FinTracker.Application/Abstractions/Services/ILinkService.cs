using FinTracker.Domain.DTOs.TransactionLinks;

namespace FinTracker.Application.Abstractions.Services;

public interface ILinkService
{
    Task<TransactionLinkDto> GetByIdAsync(Guid id, Guid userId);
    Task<TransactionLinkDto> CreateAsync(CreateTransactionLinkDto dto, Guid userId);
    Task<TransactionLinkDto> AddTransactionAsync(Guid linkId, Guid transactionId, Guid userId);
    Task RemoveTransactionAsync(Guid linkId, Guid transactionId, Guid userId);
    Task DeleteAsync(Guid id, Guid userId);
}
