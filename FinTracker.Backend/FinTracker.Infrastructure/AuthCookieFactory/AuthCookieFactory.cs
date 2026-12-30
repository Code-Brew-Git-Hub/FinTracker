using FinTracker.Infrastructure.JwtProvider;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace FinTracker.Infrastructure.AuthCookieFactory;

public class AuthCookieFactory(IOptions<JwtOptions> jwtOptions) : IAuthCookieFactory
{
    private const bool HttpOnly = true;
    private const bool Secure = true;
    private const SameSiteMode SameSite = SameSiteMode.Strict;
    private const string Path = "/";

    public CookieOptions BuildCookieOptions(CookieUseFor useFor)
    {
        var expires = useFor switch
        {
            CookieUseFor.Login => DateTimeOffset.UtcNow.AddHours(jwtOptions.Value.ExpiresHours),
            CookieUseFor.Logout => DateTimeOffset.UnixEpoch,
            _ => throw new ArgumentOutOfRangeException(nameof(useFor), useFor, null)
        };

        return new CookieOptions()
        {
            HttpOnly = HttpOnly,
            Secure = Secure,
            SameSite = SameSite,
            Path = Path,
            Expires = expires
        };
    }
}