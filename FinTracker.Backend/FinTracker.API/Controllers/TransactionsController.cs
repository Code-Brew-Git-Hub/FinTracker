using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Transactions;
using FinTracker.Domain.DTOs.Universal;
using FinTracker.Domain.Models.ModelsToHelp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinTracker.API.Controllers;

[ApiController]
[Authorize]
[Route("api/transactions")]
public class TransactionsController(
    ITransactionService transactionService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<TransactionDto>>>> GetAll(
        [FromQuery] TransactionFilter filter,
        [FromQuery] bool includeDeleted = false)
    {
        var userId = currentUserService.GetUserId();
        var result = await transactionService.GetFilteredAsync(filter, userId, includeDeleted);

        return Ok(ApiResponse.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<TransactionDto>>> GetById([FromRoute] Guid id, [FromQuery] bool includeDeleted = false)
    {
        var userId = currentUserService.GetUserId();
        var transaction = await transactionService.GetByIdAsync(id, userId, includeDeleted);

        return Ok(ApiResponse.Ok(transaction));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TransactionDto>>> Create([FromBody] CreateTransactionDto dto)
    {
        var userId = currentUserService.GetUserId();
        var createdTransaction = await transactionService.CreateAsync(dto, userId);

        return Ok(ApiResponse.Ok(createdTransaction));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<TransactionDto>>> Update([FromRoute] Guid id, [FromBody] UpdateTransactionDto dto)
    {
        var userId = currentUserService.GetUserId();
        var updatedTransaction = await transactionService.UpdateAsync(id, dto, userId);

        return Ok(ApiResponse.Ok(updatedTransaction));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> SoftDelete([FromRoute] Guid id)
    {
        var userId = currentUserService.GetUserId();
        await transactionService.SoftDeleteAsync(id, userId);

        return NoContent();
    }

    [HttpPatch("bulk")]
    public async Task<ActionResult> BulkUpdate([FromBody] BulkUpdateDto dto)
    {
        var userId = currentUserService.GetUserId();
        await transactionService.BulkUpdateAsync(dto, userId);

        return NoContent();
    }
}
