using System.ComponentModel.DataAnnotations;

namespace FinTracker.Domain.DTOs.Tags;

public class CreateTagDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }
}