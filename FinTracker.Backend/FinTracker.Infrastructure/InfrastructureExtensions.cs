using FinTracker.Application.Abstractions.Infrastructure;
using FinTracker.Infrastructure.AuthCookieFactory;
using Microsoft.Extensions.DependencyInjection;

namespace FinTracker.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IPasswordHasher, PasswordHasher.PasswordHasher>();
        serviceCollection.AddScoped<IJwtProvider, JwtProvider.JwtProvider>();
        serviceCollection.AddScoped<IAuthCookieFactory, AuthCookieFactory.AuthCookieFactory>();

        return serviceCollection;
    }
}