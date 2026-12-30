using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Transactions;
using FinTracker.Domain.DTOs.Universal;
using FinTracker.Domain.Enums;
using FinTracker.Domain.Models;
using FinTracker.Domain.Models.ModelsToHelp;
using MapsterMapper;

namespace FinTracker.Application.Services;

public class TransactionService(ITransactionRepository transactionRepository,
    IMapper mapper) : ITransactionService
{
    public async Task BulkUpdateAsync(BulkUpdateDto dto, Guid userId)
    {
        await transactionRepository.BulkUpdateAsync(dto, userId);
        await transactionRepository.SaveChangesAsync();
    }

    public async Task<TransactionDto> CreateAsync(CreateTransactionDto dto, Guid userId)
    {
        var newId = Guid.NewGuid();
        var newTransaction = new Transaction()
        {
            Id = newId,
            Amount = dto.Amount,
            Currency = dto.Currency,
            DateUtc = dto.DateUtc.ToUniversalTime(),
            Description = dto.Description,
            Comment = dto.Comment,
            Type = dto.Amount < 0 ? TransactionType.Expense : TransactionType.Income,
            IsDeleted = false,
            CategoryId = dto.CategoryId,
            ScopeId = dto.ScopeId,
            UserId = userId,
            TransactionTags = dto.TagIds.Select(tagId => new TransactionTag
            {
                TransactionId = newId,
                TagId = tagId
            }).ToList()
        };

        await transactionRepository.AddAsync(newTransaction);
        await transactionRepository.SaveChangesAsync();
        return mapper.Map<TransactionDto>(newTransaction);
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var transaction = await transactionRepository.EnsureOwnedAsync(id, userId);
        transactionRepository.Delete(transaction);
        await transactionRepository.SaveChangesAsync();
    }

    public async Task<TransactionDto> GetByIdAsync(Guid id, Guid userId, bool includeDeleted)
    {
        var transaction = await transactionRepository.EnsureOwnedAsync(id, userId, includeDeleted);

        return mapper.Map<TransactionDto>(transaction);
    }

    public async Task<TransactionDto> UpdateAsync(Guid id, UpdateTransactionDto dto, Guid userId)
    {
        var transaction = await transactionRepository.EnsureOwnedAsync(id, userId);

        if (dto.Amount != null)
        {
            transaction.Amount = (decimal)dto.Amount;
            transaction.Type = (decimal)dto.Amount < 0 ? TransactionType.Expense : TransactionType.Income;
        }
        if (dto.Currency != null)
            transaction.Currency = dto.Currency;
        if (dto.DateUtc != null)
            transaction.DateUtc = (DateTime)dto.DateUtc;
        if (dto.Description != null)
            transaction.Description = dto.Description;
        if (dto.Comment != null)
            transaction.Comment = dto.Comment;
        if (dto.CategoryId != null)
            transaction.CategoryId = dto.CategoryId.Value;
        if (dto.ScopeId != null)
            transaction.ScopeId = dto.ScopeId;
        if (dto.DeleteScope)
        {
            if (transaction.ScopeId == null)
                throw new ArgumentException($"Transaction {transaction.Id} doesn't have scope");
            transaction.ScopeId = null;
        }
        if (dto.TagIds != null && dto.TagIds.Any())
        {
            transaction.TransactionTags = dto.TagIds
                .Select(tagId => new TransactionTag
                {
                    TransactionId = transaction.Id,
                    TagId = tagId
                }).ToList();
        }

        transactionRepository.Update(transaction);
        await transactionRepository.SaveChangesAsync();

        return mapper.Map<TransactionDto>(transaction);
    }

    public async Task<PagedResponse<TransactionDto>> GetFilteredAsync(TransactionFilter filter, Guid userId, bool includeDeleted)
    {
        var total = await transactionRepository.GetFilteredCountAsync(filter, userId, includeDeleted);
        var items = await transactionRepository.GetFilteredAsync(filter, userId, includeDeleted);

        return new PagedResponse<TransactionDto>
        {
            Items = mapper.Map<List<TransactionDto>>(items).ToList(),
            Total = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task SoftDeleteAsync(Guid id, Guid userId)
    {
        var transaction = await transactionRepository.EnsureOwnedAsync(id, userId);
        transaction.IsDeleted = true;

        transactionRepository.Update(transaction);
        await transactionRepository.SaveChangesAsync();
    }
}
