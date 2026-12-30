using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.TransactionLinks;
using FinTracker.Domain.Models;
using MapsterMapper;

namespace FinTracker.Application.Services;

public class LinkService(ILinkRepository linkRepository,
    ITransactionRepository transactionRepository,
    IMapper mapper) : ILinkService
{
    public async Task<TransactionLinkDto> AddTransactionAsync(Guid linkId, Guid transactionId, Guid userId)
    {
        var link = await linkRepository.EnsureOwnedAsync(linkId, userId);

        _ = await transactionRepository.EnsureOwnedAsync(transactionId, userId);

        if (link.Entries.Any(e => e.TransactionId == transactionId))
            throw new ArgumentException($"Transaction {transactionId} already in this link");

        link.Entries.Add(new TransactionLinkEntry
        {
            TransactionLinkId = linkId,
            TransactionId = transactionId
        });

        linkRepository.Update(link);
        await linkRepository.SaveChangesAsync();

        return mapper.Map<TransactionLinkDto>(link);
    }

    public async Task<TransactionLinkDto> CreateAsync(CreateTransactionLinkDto dto, Guid userId)
    {
        if (dto.TransactionIds.Count < 2)
            throw new ArgumentException("Связь должна содержать минимум две транзакции");

        foreach (var transactionId in dto.TransactionIds)
        {
            _ = await transactionRepository.EnsureOwnedAsync(transactionId, userId);
        }

        var link = new TransactionLink
        {
            Id = Guid.NewGuid(),
            Type = dto.Type,
            UserId = userId,
            Entries = dto.TransactionIds.Select(transactionId => new TransactionLinkEntry
            {
                TransactionLinkId = default,
                TransactionId = transactionId
            }).ToList()
        };

        await linkRepository.AddAsync(link);
        await linkRepository.SaveChangesAsync();

        return mapper.Map<TransactionLinkDto>(link);
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var link = await linkRepository.EnsureOwnedAsync(id, userId);
        linkRepository.Delete(link);
        await linkRepository.SaveChangesAsync();
    }

    public async Task<TransactionLinkDto> GetByIdAsync(Guid id, Guid userId)
    {
        var link = await linkRepository.EnsureOwnedWithEntriesAsync(id, userId);
        return mapper.Map<TransactionLinkDto>(link);
    }

    public async Task RemoveTransactionAsync(Guid linkId, Guid transactionId, Guid userId)
    {
        var link = await linkRepository.EnsureOwnedWithEntriesAsync(linkId, userId);

        var entry = link.Entries.FirstOrDefault(e => e.TransactionId == transactionId)
            ?? throw new KeyNotFoundException($"Transaction {transactionId} not found in link {linkId}");

        if (link.Entries.Count <= 2)
            throw new ArgumentException("Нельзя удалить транзакцию — в связи должно быть минимум две транзакции. Удалите всю связь.");

        link.Entries.Remove(entry);

        linkRepository.Update(link);
        await linkRepository.SaveChangesAsync();
    }
}
