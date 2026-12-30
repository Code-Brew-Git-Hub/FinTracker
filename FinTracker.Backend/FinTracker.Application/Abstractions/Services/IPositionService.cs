using FinTracker.Domain.DTOs.Positions;

namespace FinTracker.Application.Abstractions.Services;

public interface IPositionService
{
    Task<List<PositionDto>> GetAllAsync(Guid transactionId, Guid userId);
    Task<PositionDto> CreateAsync(Guid transactionId, CreatePositionDto dto, Guid userId);
    Task<PositionDto> UpdateAsync(Guid transactionId, Guid itemId, UpdatePositionDto dto, Guid userId);
    Task DeleteAsync(Guid transactionId, Guid itemId, Guid userId);
}
