using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Services;
using FinTracker.Domain.Models;
using MapsterMapper;
using Moq;

namespace Application.UnitTests.Services;

public class TagServiceTests
{
    private readonly Mock<ITagRepository> _repository = new();
    private readonly IMapper _mapper = TestMapperFactory.Create();
    private readonly TagService _sut;

    public TagServiceTests()
    {
        _sut = new TagService(_repository.Object, _mapper);
    }

    [Fact]
    public async Task CreateAsync_WhenNameIsUnique_CreatesTag()
    {
        _repository.Setup(r => r.GetByNamesAsync(It.IsAny<List<string>>(), TestConstants.UserId))
            .ReturnsAsync([]);
        _repository.Setup(r => r.AddAsync(It.IsAny<Tag>())).Returns(Task.CompletedTask);
        _repository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync("vacation", TestConstants.UserId);

        Assert.Equal("vacation", result.Name);
        _repository.Verify(r => r.AddAsync(It.Is<Tag>(t => t.Name == "vacation" && t.UserId == TestConstants.UserId)), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenTagExists_ThrowsArgumentException()
    {
        _repository.Setup(r => r.GetByNamesAsync(It.IsAny<List<string>>(), TestConstants.UserId))
            .ReturnsAsync([new Tag { Id = Guid.NewGuid(), Name = "vacation", UserId = TestConstants.UserId }]);

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync("vacation", TestConstants.UserId));

        Assert.Contains("already exists", ex.Message);
        _repository.Verify(r => r.AddAsync(It.IsAny<Tag>()), Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedTags()
    {
        var tags = new List<Tag>
        {
            new() { Id = Guid.NewGuid(), Name = "work", UserId = TestConstants.UserId },
            new() { Id = Guid.NewGuid(), Name = "home", UserId = TestConstants.UserId }
        };
        _repository.Setup(r => r.GetAllAsync(TestConstants.UserId)).ReturnsAsync(tags);

        var result = await _sut.GetAllAsync(TestConstants.UserId);

        Assert.Equal(2, result.Count);
        Assert.Equal("work", result[0].Name);
    }

    [Fact]
    public async Task DeleteAsync_DeletesTag()
    {
        var id = Guid.NewGuid();
        var tag = new Tag { Id = id, Name = "vacation", UserId = TestConstants.UserId };
        _repository.Setup(r => r.GetByIdAsync(id, TestConstants.UserId)).ReturnsAsync(tag);
        _repository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        await _sut.DeleteAsync(id, TestConstants.UserId);

        _repository.Verify(r => r.Delete(tag), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
