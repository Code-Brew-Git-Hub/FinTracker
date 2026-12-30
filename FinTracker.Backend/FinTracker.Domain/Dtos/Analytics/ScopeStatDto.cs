using FinTracker.Domain.DTOs.Scopes;

namespace FinTracker.Domain.DTOs.Analytics;

public class ScopeStatDto
{
    public ScopeDto Scope { get; set; }
    public decimal Total { get; set; }
    public int Count { get; set; }
}
