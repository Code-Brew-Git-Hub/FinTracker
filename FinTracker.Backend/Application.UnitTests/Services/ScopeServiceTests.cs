using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Services;
using FinTracker.Domain.Models;
using MapsterMapper;
using Moq;

namespace Application.UnitTests.Services;

public class ScopeServiceTests
{
    private readonly Mock<IScopeRepository> _scopeRepository = new();
    private readonly Mock<ITransactionRepository> _transactionRepository = new();
    private readonly IMapper _mapper = TestMapperFactory.Create();
    private readonly ScopeService _sut;

    public ScopeServiceTests()
    {
        _sut = new ScopeService(_scopeRepository.Object, _transactionRepository.Object, _mapper);
    }

    [Fact]
    public async Task CreateAsync_WhenNameIsUnique_CreatesScope()
    {
        _scopeRepository.Setup(r => r.GetByNameAsync("Trip", TestConstants.UserId)).ReturnsAsync((Scope?)null);
        _scopeRepository.Setup(r => r.AddAsync(It.IsAny<Scope>())).Returns(Task.CompletedTask);
        _scopeRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync("Trip", TestConstants.UserId);

        Assert.Equal("Trip", result.Name);
        _scopeRepository.Verify(r => r.AddAsync(It.Is<Scope>(s => s.Name == "Trip" && s.UserId == TestConstants.UserId)), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenScopeExists_ThrowsArgumentException()
    {
        _scopeRepository.Setup(r => r.GetByNameAsync("Trip", TestConstants.UserId))
            .ReturnsAsync(new Scope { Id = Guid.NewGuid(), Name = "Trip", UserId = TestConstants.UserId });

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync("Trip", TestConstants.UserId));

        Assert.Contains("already exists", ex.Message);
    }

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsDto()
    {
        var id = Guid.NewGuid();
        _scopeRepository.Setup(r => r.GetByIdAsync(id, TestConstants.UserId))
            .ReturnsAsync(new Scope { Id = id, Name = "Trip", UserId = TestConstants.UserId });

        var result = await _sut.GetByIdAsync(id, TestConstants.UserId);

        Assert.Equal(id, result.Id);
        Assert.Equal("Trip", result.Name);
    }

    [Fact]
    public async Task GetTransactionsAsync_ReturnsTransactionsForScope()
    {
        var scopeId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        _scopeRepository.Setup(r => r.GetByIdAsync(scopeId, TestConstants.UserId))
            .ReturnsAsync(new Scope { Id = scopeId, Name = "Trip", UserId = TestConstants.UserId });
        _transactionRepository.Setup(r => r.GetByScopeIdAsync(scopeId, TestConstants.UserId))
            .ReturnsAsync(
            [
                new Transaction
                {
                    Id = Guid.NewGuid(),
                    Amount = -100,
                    Currency = "RUB",
                    CategoryId = categoryId,
                    ScopeId = scopeId,
                    UserId = TestConstants.UserId,
                    TransactionTags = []
                }
            ]);

        var result = await _sut.GetTransactionsAsync(scopeId, TestConstants.UserId);

        Assert.Single(result);
        Assert.Equal("Expense", result[0].Type);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesName()
    {
        var id = Guid.NewGuid();
        var scope = new Scope { Id = id, Name = "Old", UserId = TestConstants.UserId };
        _scopeRepository.Setup(r => r.GetByIdAsync(id, TestConstants.UserId)).ReturnsAsync(scope);
        _scopeRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await _sut.UpdateAsync(id, "New", TestConstants.UserId);

        Assert.Equal("New", result.Name);
        Assert.Equal("New", scope.Name);
    }
}
