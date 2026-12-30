using FinTracker.Application.Abstractions.Infrastructure;
using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.User;
using FinTracker.Domain.Exceptions;
using FinTracker.Domain.Models;
using MapsterMapper;

namespace FinTracker.Application.Services;

public class UserService(IUserRepository userRepository,
    IMapper mapper,
    IPasswordHasher passwordHasher,
    IJwtProvider jwtProvider) : IUserService
{
    public async Task<UserDto> Register(RegisterUserDto dto)
    {
        var email = NormalizeEmail(dto.Email);
        var existingEmail = await userRepository.GetByEmailAsync(email);
        var existingUser = await userRepository.GetByUsernameAsync(dto.UserName);

        if (existingEmail is not null)
            throw new ConflictException("Email already registered");
        if (existingUser is not null)
            throw new ConflictException("Username already registered");

        var hashedPassword = passwordHasher.GenerateHash(dto.Password);

        var user = new User()
        {
            UserId = Guid.NewGuid(),
            UserName = dto.UserName,
            Email = email,
            PasswordHash = hashedPassword
        };

        await userRepository.AddAsync(user);
        await userRepository.SaveChangesAsync();

        return mapper.Map<UserDto>(user);
    }

    public async Task<string> Login(LoginUserDto dto)
    {
        var email = NormalizeEmail(dto.Email);
        var user = await userRepository.GetByEmailAsync(email);

        if (user is null || !passwordHasher.VerifyHash(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password");

        var token = jwtProvider.GenerateToken(user);

        return token;
    }

    public async Task<UserDto> GetByIdAsync(Guid id)
    {
        var user = await userRepository.GetByIdAsync(id)
                   ?? throw new KeyNotFoundException($"User {id} not found");

        return mapper.Map<UserDto>(user);
    }

    private static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();
}