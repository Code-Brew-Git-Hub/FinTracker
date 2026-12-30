using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Categories;
using FinTracker.Domain.Models;
using MapsterMapper;
using Microsoft.Extensions.Caching.Memory;

namespace FinTracker.Application.Services;

public class CategoryService(
    ICategoryRepository categoryRepository,
    IMemoryCache memoryCache,
    IMapper mapper) : ICategoryService
{
    private static string CacheKey(Guid userId, string name) => $"{userId}:{name}";

    public async Task<CategoryDto> CreateAsync(string name, Guid userId)
    {
        var newCategory = new Category()
        {
            Id = Guid.NewGuid(),
            Name = name,
            UserId = userId
        };

        await categoryRepository.AddAsync(newCategory);
        await categoryRepository.SaveChangesAsync();

        return mapper.Map<CategoryDto>(newCategory);
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var category = await categoryRepository.GetByIdAsync(id, userId);

        if (category != null)
        {
            memoryCache.Remove(CacheKey(userId, category.Name));
            categoryRepository.Delete(category);
        }
        await categoryRepository.SaveChangesAsync();
    }

    public async Task<List<CategoryDto>> GetAllAsync(Guid userId)
    {
        var categories = await categoryRepository.GetAllAsync(userId);
        return mapper.Map<List<CategoryDto>>(categories);
    }

    public async Task<CategoryDto> GetByIdAsync(Guid id, Guid userId)
    {
        var category = await categoryRepository.EnsureOwnedAsync(id, userId);
        return mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, string name, Guid userId)
    {
        var oldCategory = await categoryRepository.EnsureOwnedAsync(id, userId);

        var oldName = oldCategory.Name;

        oldCategory.Name = name;
        categoryRepository.Update(oldCategory);
        await categoryRepository.SaveChangesAsync();

        memoryCache.Remove(CacheKey(userId, oldName));
        memoryCache.Remove(CacheKey(userId, name));

        return mapper.Map<CategoryDto>(oldCategory);
    }
}
