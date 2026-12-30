namespace FinTracker.Domain.DTOs.Positions;

public class PositionDto
{
    public string Name { get; set; }
    public decimal Amount { get; set; }
    public Guid? CategoryId { get; set; }
}
