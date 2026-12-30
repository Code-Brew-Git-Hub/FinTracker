using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Services;
using FinTracker.Domain.DTOs.Positions;
using FinTracker.Domain.Models;
using MapsterMapper;
using Moq;

namespace Application.UnitTests.Services;

public class PositionServiceTests
{
    private readonly Mock<IPositionRepository> _positionRepository = new();
    private readonly Mock<ITransactionRepository> _transactionRepository = new();
    private readonly IMapper _mapper = TestMapperFactory.Create();
    private readonly PositionService _sut;

    public PositionServiceTests()
    {
        _sut = new PositionService(_positionRepository.Object, _transactionRepository.Object, _mapper);
    }

    [Fact]
    public async Task CreateAsync_CreatesPosition()
    {
        var transactionId = Guid.NewGuid();
        var dto = new CreatePositionDto { Name = "Bread", Amount = 50 };

        _transactionRepository.Setup(r => r.GetByIdAsync(transactionId, TestConstants.UserId, true))
            .ReturnsAsync(new Transaction { Id = transactionId, CategoryId = Guid.NewGuid(), UserId = TestConstants.UserId });
        _positionRepository.Setup(r => r.AddAsync(It.IsAny<Position>())).Returns(Task.CompletedTask);
        _positionRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync(transactionId, dto, TestConstants.UserId);

        Assert.Equal("Bread", result.Name);
        Assert.Equal(50, result.Amount);
        _positionRepository.Verify(r => r.AddAsync(It.Is<Position>(p =>
            p.TransactionId == transactionId && p.Name == "Bread")), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenWrongTransaction_ThrowsArgumentException()
    {
        var transactionId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        _transactionRepository.Setup(r => r.GetByIdAsync(transactionId, TestConstants.UserId, true))
            .ReturnsAsync(new Transaction { Id = transactionId, CategoryId = Guid.NewGuid(), UserId = TestConstants.UserId });
        _positionRepository.Setup(r => r.GetByIdAsync(itemId, TestConstants.UserId))
            .ReturnsAsync(new Position
            {
                Id = itemId,
                TransactionId = Guid.NewGuid(),
                Name = "Bread",
                Amount = 50
            });

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.DeleteAsync(transactionId, itemId, TestConstants.UserId));

        Assert.Contains("does not belong", ex.Message);
    }

    [Fact]
    public async Task DeleteAsync_WhenBelongsToTransaction_Deletes()
    {
        var transactionId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        _transactionRepository.Setup(r => r.GetByIdAsync(transactionId, TestConstants.UserId, true))
            .ReturnsAsync(new Transaction { Id = transactionId, CategoryId = Guid.NewGuid(), UserId = TestConstants.UserId });
        var position = new Position
        {
            Id = itemId,
            TransactionId = transactionId,
            Name = "Bread",
            Amount = 50
        };
        _positionRepository.Setup(r => r.GetByIdAsync(itemId, TestConstants.UserId)).ReturnsAsync(position);
        _positionRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        await _sut.DeleteAsync(transactionId, itemId, TestConstants.UserId);

        _positionRepository.Verify(r => r.Delete(position), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPositions()
    {
        var transactionId = Guid.NewGuid();
        _transactionRepository.Setup(r => r.GetByIdAsync(transactionId, TestConstants.UserId, true))
            .ReturnsAsync(new Transaction { Id = transactionId, CategoryId = Guid.NewGuid(), UserId = TestConstants.UserId });
        _positionRepository.Setup(r => r.GetAllByTransactionIdAsync(transactionId))
            .ReturnsAsync(
            [
                new Position { Id = Guid.NewGuid(), TransactionId = transactionId, Name = "Bread", Amount = 50 }
            ]);

        var result = await _sut.GetAllAsync(transactionId, TestConstants.UserId);

        Assert.Single(result);
        Assert.Equal("Bread", result[0].Name);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesFields()
    {
        var transactionId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var item = new Position
        {
            Id = itemId,
            TransactionId = transactionId,
            Name = "Bread",
            Amount = 50
        };

        _transactionRepository.Setup(r => r.GetByIdAsync(transactionId, TestConstants.UserId, true))
            .ReturnsAsync(new Transaction { Id = transactionId, CategoryId = Guid.NewGuid(), UserId = TestConstants.UserId });
        _positionRepository.Setup(r => r.GetByIdAsync(itemId, TestConstants.UserId)).ReturnsAsync(item);
        _positionRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await _sut.UpdateAsync(transactionId, itemId, new UpdatePositionDto
        {
            Name = "Milk",
            Amount = 80,
            CategoryId = categoryId
        }, TestConstants.UserId);

        Assert.Equal("Milk", result.Name);
        Assert.Equal(80, result.Amount);
        Assert.Equal(categoryId, item.CategoryId);
    }
}
