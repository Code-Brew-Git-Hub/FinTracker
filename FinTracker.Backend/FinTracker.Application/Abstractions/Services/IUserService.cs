using FinTracker.Domain.DTOs.User;

namespace FinTracker.Application.Abstractions.Services;

public interface IUserService
{
    Task<UserDto> Register(RegisterUserDto dto);
    Task<string> Login(LoginUserDto dto);

    Task<UserDto> GetByIdAsync(Guid id);
}