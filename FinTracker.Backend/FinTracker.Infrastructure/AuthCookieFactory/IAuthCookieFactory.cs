using Microsoft.AspNetCore.Http;

namespace FinTracker.Infrastructure.AuthCookieFactory;

public interface IAuthCookieFactory
{
    CookieOptions BuildCookieOptions(CookieUseFor useFor);
}