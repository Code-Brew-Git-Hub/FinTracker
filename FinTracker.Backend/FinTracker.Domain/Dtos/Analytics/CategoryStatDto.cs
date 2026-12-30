using FinTracker.Domain.DTOs.Categories;

namespace FinTracker.Domain.DTOs.Analytics;

public class CategoryStatDto
{
    public CategoryDto Category { get; set; }
    public decimal Total { get; set; }
    public int Count { get; set; }
    public decimal Percent { get; set; }
}
