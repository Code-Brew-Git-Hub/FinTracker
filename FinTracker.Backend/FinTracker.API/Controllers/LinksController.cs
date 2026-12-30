using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.TransactionLinks;
using FinTracker.Domain.DTOs.Universal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinTracker.API.Controllers;

[ApiController]
[Authorize]
[Route("api/links")]
public class LinksController(
    ILinkService linkService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<TransactionLinkDto>>> GetById([FromRoute] Guid id)
    {
        var userId = currentUserService.GetUserId();
        var link = await linkService.GetByIdAsync(id, userId);

        return Ok(ApiResponse.Ok(link));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TransactionLinkDto>>> Create([FromBody] CreateTransactionLinkDto dto)
    {
        var userId = currentUserService.GetUserId();
        var createdLink = await linkService.CreateAsync(dto, userId);

        return Ok(ApiResponse.Ok(createdLink));
    }

    [HttpPost("{id:guid}/transactions")]
    public async Task<ActionResult<ApiResponse<TransactionLinkDto>>> AddTransaction([FromRoute] Guid id, [FromBody] AddTransactionToLinkDto dto)
    {
        var userId = currentUserService.GetUserId();
        var link = await linkService.AddTransactionAsync(id, dto.TransactionId, userId);

        return Ok(ApiResponse.Ok(link));
    }

    [HttpDelete("{id:guid}/transactions/{transactionId:guid}")]
    public async Task<ActionResult> RemoveTransaction([FromRoute] Guid id, [FromRoute] Guid transactionId)
    {
        var userId = currentUserService.GetUserId();
        await linkService.RemoveTransactionAsync(id, transactionId, userId);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete([FromRoute] Guid id)
    {
        var userId = currentUserService.GetUserId();
        await linkService.DeleteAsync(id, userId);

        return NoContent();
    }
}
