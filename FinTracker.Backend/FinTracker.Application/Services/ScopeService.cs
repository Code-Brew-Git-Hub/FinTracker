using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Scopes;
using FinTracker.Domain.DTOs.Transactions;
using FinTracker.Domain.Models;
using MapsterMapper;

namespace FinTracker.Application.Services;

public class ScopeService(IScopeRepository scopeRepository,
    ITransactionRepository transactionRepository,
    IMapper mapper) : IScopeService
{
    public async Task<ScopeDto> CreateAsync(string name, Guid userId)
    {
        var existing = await scopeRepository.GetByNameAsync(name, userId);
        if (existing != null)
            throw new ArgumentException($"Scope '{name}' already exists");

        var newScope = new Scope()
        {
            Id = Guid.NewGuid(),
            Name = name,
            UserId = userId
        };

        await scopeRepository.AddAsync(newScope);
        await scopeRepository.SaveChangesAsync();

        return mapper.Map<ScopeDto>(newScope);
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var scope = await scopeRepository.EnsureOwnedAsync(id, userId);
        scopeRepository.Delete(scope);
        await scopeRepository.SaveChangesAsync();
    }

    public async Task<List<ScopeDto>> GetAllAsync(Guid userId)
    {
        var scopes = await scopeRepository.GetAllAsync(userId);
        return mapper.Map<List<ScopeDto>>(scopes);
    }

    public async Task<ScopeDto> GetByIdAsync(Guid id, Guid userId)
    {
        var scope = await scopeRepository.EnsureOwnedAsync(id, userId);
        return mapper.Map<ScopeDto>(scope);
    }

    public async Task<List<TransactionDto>> GetTransactionsAsync(Guid scopeId, Guid userId)
    {
        _ = await scopeRepository.EnsureOwnedAsync(scopeId, userId);

        var transactions = await transactionRepository.GetByScopeIdAsync(scopeId, userId);

        return mapper.Map<List<TransactionDto>>(transactions);
    }

    public async Task<ScopeDto> UpdateAsync(Guid id, string name, Guid userId)
    {
        var scope = await scopeRepository.EnsureOwnedAsync(id, userId);

        scope.Name = name;

        scopeRepository.Update(scope);
        await scopeRepository.SaveChangesAsync();

        return mapper.Map<ScopeDto>(scope);
    }
}
