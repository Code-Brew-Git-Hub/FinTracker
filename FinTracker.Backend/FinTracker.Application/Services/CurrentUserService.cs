using System.Security.Claims;
using FinTracker.Application.Abstractions.Services;
using Microsoft.AspNetCore.Http;

namespace FinTracker.Application.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public Guid GetUserId()
    {
        var value = httpContextAccessor.HttpContext?
            .User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(value, out var userId))
            throw new UnauthorizedAccessException("User is not authenticated");
        return userId;
    }
}