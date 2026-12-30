using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Tags;
using FinTracker.Domain.DTOs.Universal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinTracker.API.Controllers;

[ApiController]
[Authorize]
[Route("/api/tags")]
public class TagsController(
    ITagService tagService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<TagDto[]>>> GetAll()
    {
        var userId = currentUserService.GetUserId();
        var tags = await tagService.GetAllAsync(userId);

        return Ok(ApiResponse.Ok(tags));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TagDto>>> Create([FromBody] CreateTagDto dto)
    {
        var userId = currentUserService.GetUserId();
        var createdTag = await tagService.CreateAsync(dto.Name, userId);

        return Ok(ApiResponse.Ok(createdTag));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete([FromRoute] Guid id)
    {
        var userId = currentUserService.GetUserId();
        await tagService.DeleteAsync(id, userId);

        return NoContent();
    }
}
