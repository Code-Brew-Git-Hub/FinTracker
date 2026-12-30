using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Domain.Models;

namespace FinTracker.Application;

public static class RepositoryExtensions
{
    public static async Task<T> EnsureOwnedAsync<T>(
        this IRepository<T> repository, Guid id, Guid userId)
        where T : class
    {
        var entity = await repository.GetByIdAsync(id, userId);
        if (entity is null)
            throw new KeyNotFoundException($"{typeof(T).Name} {id} not found");

        return entity;
    }
}

public static class LinkRepositoryExtensions
{
    public static async Task<TransactionLink> EnsureOwnedWithEntriesAsync(
        this ILinkRepository repository,
        Guid id,
        Guid userId)
    {
        var link = await repository.GetByIdWithEntriesAsync(id, userId);
        if (link is null)
            throw new KeyNotFoundException($"Link {id} not found");

        return link;
    }
}

public static class TransactionRepositoryExtensions
{
    public static async Task<Transaction> EnsureOwnedAsync(
        this ITransactionRepository repository,
        Guid id,
        Guid userId,
        bool includeDeleted = true)
    {
        var transaction = await repository.GetByIdAsync(id, userId, includeDeleted);
        if (transaction is null)
            throw new KeyNotFoundException($"Transaction {id} not found");

        return transaction;
    }
}
