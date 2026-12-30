using FinTracker.Application.Abstractions.Services;
using FinTracker.Domain.DTOs.Universal;
using FinTracker.Domain.DTOs.User;
using FinTracker.Infrastructure.AuthCookieFactory;
using FinTracker.Infrastructure.JwtProvider;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace FinTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(
    IUserService userService,
    ICurrentUserService currentUserService,
    IOptions<JwtOptions> jwtOptions,
    IAuthCookieFactory cookieFactory) : ControllerBase
{
    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Register([FromBody] RegisterUserDto dto)
    {
        var user = await userService.Register(dto);

        return CreatedAtAction(
            nameof(GetById),
            ApiResponse.Ok(user));
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<ApiResponse<object?>>> Login([FromBody] LoginUserDto dto)
    {
        var token = await userService.Login(dto);

        HttpContext.Response.Cookies.Append(
            jwtOptions.Value.CookieName,
            token,
            cookieFactory.BuildCookieOptions(CookieUseFor.Login));

        return Ok(ApiResponse.Ok<object?>(null));
    }

    [HttpPost("logout")]
    [Authorize]
    public ActionResult<ApiResponse<object?>> Logout()
    {
        HttpContext.Response.Cookies.Delete(
            jwtOptions.Value.CookieName,
            cookieFactory.BuildCookieOptions(CookieUseFor.Logout));

        return Ok(ApiResponse.Ok<object?>(null));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById()
    {
        var currentUserId = currentUserService.GetUserId();

        var user = await userService.GetByIdAsync(currentUserId);
        return Ok(ApiResponse.Ok(user));
    }
}
