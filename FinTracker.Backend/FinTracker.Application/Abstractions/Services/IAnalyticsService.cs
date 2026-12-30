using FinTracker.Domain.DTOs.Analytics;
using FinTracker.Domain.Enums;

namespace FinTracker.Application.Abstractions.Services;

public interface IAnalyticsService
{
    Task<AnalyticsSummaryDto> GetSummaryAsync(AnalyticsFilterDto filter, Guid userId);
    Task<List<CategoryStatDto>> GetByCategoryAsync(AnalyticsFilterDto filter, Guid userId);
    Task<List<TagStatDto>> GetByTagAsync(AnalyticsFilterDto filter, Guid userId);
    Task<IEnumerable<ScopeStatDto>> GetByScopeAsync(AnalyticsFilterDto filter, Guid userId);
    Task<List<TimeStatDto>> GetByTimeAsync(AnalyticsFilterDto filter, TimeGrouping grouping, Guid userId);
}
