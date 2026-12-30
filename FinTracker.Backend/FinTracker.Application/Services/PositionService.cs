using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Positions;
using FinTracker.Domain.Models;
using MapsterMapper;

namespace FinTracker.Application.Services;

public class PositionService(IPositionRepository itemRepository,
    ITransactionRepository transactionRepository,
    IMapper mapper) : IPositionService
{
    public async Task<PositionDto> CreateAsync(Guid transactionId, CreatePositionDto dto, Guid userId)
    {
        _ = await transactionRepository.EnsureOwnedAsync(transactionId, userId);

        var item = new Position
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Amount = dto.Amount,
            TransactionId = transactionId,
            CategoryId = dto.CategoryId
        };

        await itemRepository.AddAsync(item);
        await itemRepository.SaveChangesAsync();

        return mapper.Map<PositionDto>(item);
    }

    public async Task DeleteAsync(Guid transactionId, Guid itemId, Guid userId)
    {
        _ = await transactionRepository.EnsureOwnedAsync(transactionId, userId);

        var item = await itemRepository.EnsureOwnedAsync(itemId, userId);

        if (item.TransactionId != transactionId)
            throw new ArgumentException($"Item {itemId} does not belong to transaction {transactionId}");

        itemRepository.Delete(item);
        await itemRepository.SaveChangesAsync();
    }

    public async Task<List<PositionDto>> GetAllAsync(Guid transactionId, Guid userId)
    {
        _ = await transactionRepository.EnsureOwnedAsync(transactionId, userId);

        var position = await itemRepository.GetAllByTransactionIdAsync(transactionId);
        return mapper.Map<List<PositionDto>>(position);
    }

    public async Task<PositionDto> UpdateAsync(Guid transactionId, Guid itemId, UpdatePositionDto dto, Guid userId)
    {
        _ = await transactionRepository.EnsureOwnedAsync(transactionId, userId);

        var item = await itemRepository.EnsureOwnedAsync(itemId, userId);

        if (item.TransactionId != transactionId)
            throw new ArgumentException($"Item {itemId} does not belong to transaction {transactionId}");

        if (dto.Name != null)
            item.Name = dto.Name;

        if (dto.Amount != null)
            item.Amount = dto.Amount.Value;

        if (dto.CategoryId != null)
            item.CategoryId = dto.CategoryId;

        itemRepository.Update(item);
        await itemRepository.SaveChangesAsync();

        return mapper.Map<PositionDto>(item);
    }
}
