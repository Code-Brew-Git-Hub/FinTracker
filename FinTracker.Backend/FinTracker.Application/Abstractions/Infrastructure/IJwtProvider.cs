using FinTracker.Domain.Models;

namespace FinTracker.Application.Abstractions.Infrastructure;

public interface IJwtProvider
{
    public string GenerateToken(User user);
}