using FinTracker.Domain.DTOs.Tags;

namespace FinTracker.Application.Abstractions.Services;

public interface ITagService
{
    Task<List<TagDto>> GetAllAsync(Guid userId);
    Task<TagDto> CreateAsync(string name, Guid userId);
    Task DeleteAsync(Guid id, Guid userId);
}
