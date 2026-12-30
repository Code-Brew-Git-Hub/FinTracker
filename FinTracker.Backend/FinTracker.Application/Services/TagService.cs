using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Tags;
using FinTracker.Domain.Models;
using MapsterMapper;

namespace FinTracker.Application.Services;

public class TagService(ITagRepository tagRepository,
    IMapper mapper) : ITagService
{
    public async Task<TagDto> CreateAsync(string name, Guid userId)
    {
        var existing = await tagRepository.GetByNamesAsync([name], userId);
        if (existing.Any())
            throw new ArgumentException($"Tag '{name}' already exists");

        var tag = new Tag()
        {
            Id = Guid.NewGuid(),
            Name = name,
            UserId = userId
        };

        await tagRepository.AddAsync(tag);
        await tagRepository.SaveChangesAsync();

        return mapper.Map<TagDto>(tag);
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var tag = await tagRepository.EnsureOwnedAsync(id, userId);
        tagRepository.Delete(tag);
        await tagRepository.SaveChangesAsync();
    }

    public async Task<List<TagDto>> GetAllAsync(Guid userId)
    {
        var tags = await tagRepository.GetAllAsync(userId);

        return mapper.Map<List<TagDto>>(tags);
    }
}
