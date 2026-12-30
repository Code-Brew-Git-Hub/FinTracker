using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Scopes;
using FinTracker.Domain.DTOs.Transactions;
using FinTracker.Domain.DTOs.Universal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinTracker.API.Controllers;

[ApiController]
[Authorize]
[Route("/api/scopes")]
public class ScopesController(
    IScopeService scopeService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<ScopeDto[]>>> GetAll()
    {
        var userId = currentUserService.GetUserId();
        var scopes = await scopeService.GetAllAsync(userId);

        return Ok(ApiResponse.Ok(scopes));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ScopeDto>>> GetById([FromRoute] Guid id)
    {
        var userId = currentUserService.GetUserId();
        var scope = await scopeService.GetByIdAsync(id, userId);

        return Ok(ApiResponse.Ok(scope));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ScopeDto>>> Create([FromBody] CreateScopeDto dto)
    {
        var userId = currentUserService.GetUserId();
        var createdScope = await scopeService.CreateAsync(dto.Name, userId);

        return Ok(ApiResponse.Ok(createdScope));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ScopeDto>>> Update([FromRoute] Guid id, [FromBody] UpdateScopeDto dto)
    {
        var userId = currentUserService.GetUserId();
        var updatedScope = await scopeService.UpdateAsync(id, dto.Name, userId);

        return Ok(ApiResponse.Ok(updatedScope));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete([FromRoute] Guid id)
    {
        var userId = currentUserService.GetUserId();
        await scopeService.DeleteAsync(id, userId);

        return NoContent();
    }

    [HttpGet("{scopeId:guid}/transactions")]
    public async Task<ActionResult<ApiResponse<TransactionDto[]>>> GetTransactions(Guid scopeId)
    {
        var userId = currentUserService.GetUserId();
        var transactions = await scopeService.GetTransactionsAsync(scopeId, userId);

        return Ok(ApiResponse.Ok(transactions));
    }
}
