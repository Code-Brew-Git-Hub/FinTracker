using System.ComponentModel.DataAnnotations;

namespace FinTracker.Domain.DTOs.User;

public class LoginUserDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    [MinLength(8)]
    [MaxLength(32)]
    public string Password { get; set; } = string.Empty;
}