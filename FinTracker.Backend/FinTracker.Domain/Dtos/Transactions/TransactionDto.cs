using FinTracker.Domain.DTOs.Categories;
using FinTracker.Domain.DTOs.Scopes;
using FinTracker.Domain.DTOs.Tags;

namespace FinTracker.Domain.DTOs.Transactions;

public class TransactionDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public DateTime DateUtc { get; set; }
    public string? Description { get; set; }
    public string? Comment { get; set; }
    public string Type { get; set; }
    public bool IsDeleted { get; set; }

    public CategoryDto Category { get; set; }
    public ScopeDto? Scope { get; set; }
    public List<TagDto> Tags { get; set; } = [];
}
