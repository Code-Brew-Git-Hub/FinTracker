using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Services;
using FinTracker.Domain.Models;
using MapsterMapper;
using Microsoft.Extensions.Caching.Memory;
using Moq;

namespace Application.UnitTests.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repository = new();
    private readonly IMemoryCache _memoryCache = new MemoryCache(new MemoryCacheOptions());
    private readonly IMapper _mapper = TestMapperFactory.Create();
    private readonly CategoryService _sut;

    public CategoryServiceTests()
    {
        _sut = new CategoryService(_repository.Object, _memoryCache, _mapper);
    }

    [Fact]
    public async Task CreateAsync_AddsCategoryAndReturnsDto()
    {
        Category? captured = null;
        _repository
            .Setup(r => r.AddAsync(It.IsAny<Category>()))
            .Callback<Category>(c => captured = c)
            .Returns(Task.CompletedTask);
        _repository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync("Food", TestConstants.UserId);

        Assert.NotNull(captured);
        Assert.Equal("Food", captured!.Name);
        Assert.Equal(TestConstants.UserId, captured.UserId);
        Assert.Equal("Food", result.Name);
        _repository.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedCategories()
    {
        var categories = new List<Category>
        {
            new() { Id = Guid.NewGuid(), Name = "Food", UserId = TestConstants.UserId },
            new() { Id = Guid.NewGuid(), Name = "Transport", UserId = TestConstants.UserId }
        };
        _repository.Setup(r => r.GetAllAsync(TestConstants.UserId)).ReturnsAsync(categories);

        var result = await _sut.GetAllAsync(TestConstants.UserId);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, c => c.Name == "Food");
        Assert.Contains(result, c => c.Name == "Transport");
    }

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsDto()
    {
        var id = Guid.NewGuid();
        _repository.Setup(r => r.GetByIdAsync(id, TestConstants.UserId))
            .ReturnsAsync(new Category { Id = id, Name = "Food", UserId = TestConstants.UserId });

        var result = await _sut.GetByIdAsync(id, TestConstants.UserId);

        Assert.Equal(id, result.Id);
        Assert.Equal("Food", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ThrowsKeyNotFoundException()
    {
        var id = Guid.NewGuid();
        _repository.Setup(r => r.GetByIdAsync(id, TestConstants.UserId)).ReturnsAsync((Category?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.GetByIdAsync(id, TestConstants.UserId));
    }

    [Fact]
    public async Task UpdateAsync_UpdatesNameAndClearsCache()
    {
        var id = Guid.NewGuid();
        var category = new Category { Id = id, Name = "Old", UserId = TestConstants.UserId };
        _repository.Setup(r => r.GetByIdAsync(id, TestConstants.UserId)).ReturnsAsync(category);
        _repository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var oldKey = $"{TestConstants.UserId}:Old";
        var newKey = $"{TestConstants.UserId}:New";
        _memoryCache.Set(oldKey, "cached");
        _memoryCache.Set(newKey, "cached");

        var result = await _sut.UpdateAsync(id, "New", TestConstants.UserId);

        Assert.Equal("New", result.Name);
        Assert.False(_memoryCache.TryGetValue(oldKey, out _));
        Assert.False(_memoryCache.TryGetValue(newKey, out _));
    }

    [Fact]
    public async Task DeleteAsync_WhenExists_ClearsCacheAndDeletes()
    {
        var id = Guid.NewGuid();
        _repository.Setup(r => r.GetByIdAsync(id, TestConstants.UserId))
            .ReturnsAsync(new Category { Id = id, Name = "Food", UserId = TestConstants.UserId });
        _repository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        _memoryCache.Set($"{TestConstants.UserId}:Food", "cached");

        await _sut.DeleteAsync(id, TestConstants.UserId);

        Assert.False(_memoryCache.TryGetValue($"{TestConstants.UserId}:Food", out _));
        _repository.Verify(r => r.Delete(It.Is<Category>(c => c.Id == id)), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenNotFound_StillDeletesWithoutCacheClear()
    {
        var id = Guid.NewGuid();
        _repository.Setup(r => r.GetByIdAsync(id, TestConstants.UserId)).ReturnsAsync((Category?)null);
        _repository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        _memoryCache.Set($"{TestConstants.UserId}:Food", "cached");

        await _sut.DeleteAsync(id, TestConstants.UserId);

        Assert.True(_memoryCache.TryGetValue($"{TestConstants.UserId}:Food", out _));
        _repository.Verify(r => r.Delete(It.IsAny<Category>()), Times.Never);
    }
}
