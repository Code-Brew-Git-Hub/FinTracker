using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Categories;
using FinTracker.Domain.DTOs.Universal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinTracker.API.Controllers;

[ApiController]
[Authorize]
[Route("api/categories")]
public class CategoriesController(
    ICategoryService categoryService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<CategoryDto>>>> GetAll()
    {
        var userId = currentUserService.GetUserId();
        var categories = await categoryService.GetAllAsync(userId);

        return Ok(ApiResponse.Ok(categories));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> GetById([FromRoute] Guid id)
    {
        var userId = currentUserService.GetUserId();
        var category = await categoryService.GetByIdAsync(id, userId);

        return Ok(ApiResponse.Ok(category));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> Create([FromBody] CreateCategoryDto dto)
    {
        var userId = currentUserService.GetUserId();
        var createdCategory = await categoryService.CreateAsync(dto.Name, userId);

        return Ok(ApiResponse.Ok(createdCategory));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> Update([FromRoute] Guid id, [FromBody] UpdateCategoryDto dto)
    {
        var userId = currentUserService.GetUserId();
        var updatedCategory = await categoryService.UpdateAsync(id, dto.Name, userId);

        return Ok(ApiResponse.Ok(updatedCategory));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete([FromRoute] Guid id)
    {
        var userId = currentUserService.GetUserId();
        await categoryService.DeleteAsync(id, userId);
        return NoContent();
    }
}
