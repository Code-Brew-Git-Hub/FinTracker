using FinTracker.Domain.DTOs.Categories;

namespace FinTracker.Application.Abstractions.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync(Guid userId);
    Task<CategoryDto> GetByIdAsync(Guid id, Guid userId);
    Task<CategoryDto> CreateAsync(string name, Guid userId);
    Task<CategoryDto> UpdateAsync(Guid id, string name, Guid userId);
    Task DeleteAsync(Guid id, Guid userId);
}
