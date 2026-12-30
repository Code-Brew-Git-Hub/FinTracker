using FinTracker.Domain.DTOs.Tags;

namespace FinTracker.Domain.DTOs.Analytics;

public class TagStatDto
{
    public TagDto Tag { get; set; }
    public decimal Total { get; set; }
    public int Count { get; set; }
}
