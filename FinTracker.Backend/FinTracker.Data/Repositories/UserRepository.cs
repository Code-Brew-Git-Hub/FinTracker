using FinTracker.Application.Abstractions.Repositories;
using FinTracker.Domain.Exceptions;
using FinTracker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FinTracker.Data.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public async Task AddAsync(User user)
    {
        await context.Users.AddAsync(user);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Email == email);
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.UserName == username);
    }


    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.UserId == id);
    }

    public async Task SaveChangesAsync()
    {
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsEmailUniqueViolation(ex))
        {
            throw new ConflictException("Email already registered");
        }
    }

    private static bool IsEmailUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is PostgresException pgEx
               && pgEx.SqlState == PostgresErrorCodes.UniqueViolation
               && pgEx.ConstraintName == "IX_Users_Email";
    }
}