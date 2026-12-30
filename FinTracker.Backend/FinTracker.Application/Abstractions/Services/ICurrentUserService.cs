namespace FinTracker.Application.Abstractions.Services;

public interface ICurrentUserService
{
    Guid GetUserId();
}