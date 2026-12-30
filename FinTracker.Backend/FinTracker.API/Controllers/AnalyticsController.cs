using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Analytics;
using FinTracker.Domain.DTOs.Universal;
using FinTracker.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinTracker.API.Controllers;

[ApiController]
[Authorize]
[Route("api/analytics")]
public class AnalyticsController(
    IAnalyticsService analyticsService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<AnalyticsSummaryDto>>> GetSummary([FromQuery] AnalyticsFilterDto filter)
    {
        var userId = currentUserService.GetUserId();
        var summary = await analyticsService.GetSummaryAsync(filter, userId);
        return Ok(ApiResponse.Ok(summary));
    }

    [HttpGet("by-category")]
    public async Task<ActionResult<ApiResponse<CategoryStatDto[]>>> GetByCategory([FromQuery] AnalyticsFilterDto filter)
    {
        var userId = currentUserService.GetUserId();
        var stats = await analyticsService.GetByCategoryAsync(filter, userId);
        return Ok(ApiResponse.Ok(stats));
    }

    [HttpGet("by-scope")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ScopeStatDto>>>> GetByScope([FromQuery] AnalyticsFilterDto filter)
    {
        var userId = currentUserService.GetUserId();
        var stats = await analyticsService.GetByScopeAsync(filter, userId);
        return Ok(ApiResponse.Ok(stats));
    }

    [HttpGet("by-tag")]
    public async Task<ActionResult<ApiResponse<TagStatDto[]>>> GetByTag([FromQuery] AnalyticsFilterDto filter)
    {
        var userId = currentUserService.GetUserId();
        var stats = await analyticsService.GetByTagAsync(filter, userId);
        return Ok(ApiResponse.Ok(stats));
    }

    [HttpGet("by-time")]
    public async Task<ActionResult<ApiResponse<TimeStatDto[]>>> GetByTime(
        [FromQuery] AnalyticsFilterDto filter,
        [FromQuery] TimeGrouping grouping = TimeGrouping.Month)
    {
        var userId = currentUserService.GetUserId();
        var stats = await analyticsService.GetByTimeAsync(filter, grouping, userId);
        return Ok(ApiResponse.Ok(stats));
    }
}
