using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Positions;
using FinTracker.Domain.DTOs.Universal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinTracker.API.Controllers;

[ApiController]
[Authorize]
[Route("api/transactions/{transactionId:guid}/items")]
public class PositionsController(
    IPositionService itemService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PositionDto[]>>> GetAll([FromRoute] Guid transactionId)
    {
        var userId = currentUserService.GetUserId();
        var items = await itemService.GetAllAsync(transactionId, userId);

        return Ok(ApiResponse.Ok(items));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PositionDto>>> Create([FromRoute] Guid transactionId, [FromBody] CreatePositionDto dto)
    {
        var userId = currentUserService.GetUserId();
        var createdItem = await itemService.CreateAsync(transactionId, dto, userId);

        return Ok(ApiResponse.Ok(createdItem));
    }

    [HttpPut("{itemId:guid}")]
    public async Task<ActionResult<ApiResponse<PositionDto>>> Update([FromRoute] Guid transactionId, [FromRoute] Guid itemId, [FromBody] UpdatePositionDto dto)
    {
        var userId = currentUserService.GetUserId();
        var updatedItem = await itemService.UpdateAsync(transactionId, itemId, dto, userId);

        return Ok(ApiResponse.Ok(updatedItem));
    }

    [HttpDelete("{itemId:guid}")]
    public async Task<ActionResult> Delete([FromRoute] Guid transactionId, [FromRoute] Guid itemId)
    {
        var userId = currentUserService.GetUserId();
        await itemService.DeleteAsync(transactionId, itemId, userId);

        return NoContent();
    }
}
