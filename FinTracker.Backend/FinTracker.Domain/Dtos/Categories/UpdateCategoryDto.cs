using System.ComponentModel.DataAnnotations;

namespace FinTracker.Domain.DTOs.Categories;

public class UpdateCategoryDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
}
