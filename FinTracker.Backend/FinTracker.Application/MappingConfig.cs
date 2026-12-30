using FinTracker.Domain.DTOs.Categories;
using FinTracker.Domain.DTOs.Positions;
using FinTracker.Domain.DTOs.Scopes;
using FinTracker.Domain.DTOs.Tags;
using FinTracker.Domain.DTOs.TransactionLinks;
using FinTracker.Domain.DTOs.Transactions;
using FinTracker.Domain.DTOs.User;
using FinTracker.Domain.Models;
using Mapster;

namespace FinTracker.Application;

public static class MappingConfig
{
    public static void Configure()
    {
        // Category
        TypeAdapterConfig<Category, CategoryDto>.NewConfig();

        // Tag
        TypeAdapterConfig<Tag, TagDto>.NewConfig();

        // Scope
        TypeAdapterConfig<Scope, ScopeDto>.NewConfig();

        // Transaction → TransactionDto
        // Tags приходят через промежуточную таблицу TransactionTags
        TypeAdapterConfig<Transaction, TransactionDto>.NewConfig()
            .Map(dest => dest.Tags,
                 src => src.TransactionTags.Select(tt => tt.Tag).Adapt<List<TagDto>>())
            .Map(dest => dest.Type,
                src => src.Type.ToString());

        // CreateTransactionDto → Transaction
        TypeAdapterConfig<CreateTransactionDto, Transaction>.NewConfig()
            .Map(dest => dest.Id, _ => Guid.NewGuid())
            .Map(dest => dest.IsDeleted, _ => false)
            .Ignore(dest => dest.TransactionTags)
            .Ignore(dest => dest.Category)
            .Ignore(dest => dest.Scope);

        // TransactionItem
        TypeAdapterConfig<Position, PositionDto>.NewConfig();

        // TransactionLink — транзакции берём через Entries
        TypeAdapterConfig<TransactionLink, TransactionLinkDto>.NewConfig()
            .Map(dest => dest.Type,
                 src => src.Type.ToString())
            .Map(dest => dest.Transactions,
                 src => src.Entries.Select(e => e.Transaction).Adapt<List<TransactionDto>>());

        // User
        TypeAdapterConfig<User, UserDto>.NewConfig()
            .Map(dest => dest.UserId, src => src.UserId)
            .Map(dest => dest.UserName, src => src.UserName)
            .Map(dest => dest.Email, src => src.Email);
    }
}