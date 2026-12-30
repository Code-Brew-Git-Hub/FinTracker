using System.Text;
using System.Threading.RateLimiting;
using FinTracker.Application;
using FinTracker.Data;
using FinTracker.Domain.DTOs.Universal;
using FinTracker.Domain.Exceptions;
using FinTracker.Infrastructure;
using FinTracker.Infrastructure.JwtProvider;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FinTracker.API;

public static class AppExtensions
{
    // builder configuration
    public static void ConfigureBuilder(this WebApplicationBuilder builder)
    {
        builder.ConfigureCors();
        builder.ConfigureOptions();
        builder.ConfigureMapping();
        builder.ConfigureContext();
        builder.ConfigureHttpContextAccessor();
        builder.ConfigureRepositories();
        builder.ConfigureServices();
        builder.ConfigureRateLimiting();
        builder.ConfigureInfrastructure();
        builder.ConfigureParser();
        builder.ConfigureMemoryCache();
        builder.ConfigureSwagger();
        builder.ConfigureValidationErrorsHandler();

        builder.ConfigureAuthentication();
        builder.ConfigureAuthorization();

        builder.Services.AddControllers();
    }

    #region Builder Configurations
    private static void ConfigureCors(this WebApplicationBuilder builder)
    {
        var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()!;

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("Dev", policy =>
            {
                policy
                    .WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
    }

    private static void ConfigureOptions(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<JwtOptions>(options =>
        {
            options.SecretKey = builder.Configuration["JWT_SECRET_KEY"]
                                ?? throw new InvalidOperationException("env-parameter JWT_SECRET_KEY is required");
            options.ExpiresHours = int.Parse(builder.Configuration["JWT_EXPIRES_HOURS"]
                                             ?? throw new InvalidOperationException("env-parameter JWT_EXPIRES_HOURS is required"));
            options.CookieName = builder.Configuration["JWT_COOKIE_NAME"]
                                 ?? throw new InvalidOperationException("env-parameter JWT_COOKIE_NAME is required");
            options.Issuer = builder.Configuration["JWT_ISSUER"]
                             ?? throw new InvalidOperationException("env-parameter JWT_ISSUER is required");
            options.Audience = builder.Configuration["JWT_AUDIENCE"]
                               ?? throw new InvalidOperationException("env-parameter JWT_AUDIENCE is required");
        });
    }

    private static void ConfigureMapping(this WebApplicationBuilder builder)
        => builder.Services.AddMapper();

    private static void ConfigureContext(this WebApplicationBuilder builder)
        => builder.Services.AddContext();

    private static void ConfigureHttpContextAccessor(this WebApplicationBuilder builder)
        => builder.Services.AddHttpContextAccessor();

    private static void ConfigureRepositories(this WebApplicationBuilder builder)
        => builder.Services.AddRepositories();
    private static void ConfigureServices(this WebApplicationBuilder builder)
        => builder.Services.AddServices();

    private static void ConfigureRateLimiting(this WebApplicationBuilder builder)
    {
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("auth", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,              // 5 попыток
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));
            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.HttpContext.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail("Too many requests. Try again later."),
                    token);
            };
        });
    }

    private static void ConfigureInfrastructure(this WebApplicationBuilder builder)
        => builder.Services.AddInfrastructure();
    private static void ConfigureParser(this WebApplicationBuilder builder)
        => builder.Services.AddParser();

    private static void ConfigureSwagger(this WebApplicationBuilder builder)
    {
        if (builder.Environment.IsDevelopment())
            builder.Services.AddSwaggerGen();
    }

    private static void ConfigureMemoryCache(this WebApplicationBuilder builder)
        => builder.Services.AddMemoryCache();

    private static void ConfigureValidationErrorsHandler(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(e => e.Value?.Errors.Count > 0)
                        .SelectMany(e => e.Value!.Errors.Select(err =>
                            string.IsNullOrEmpty(err.ErrorMessage)
                                ? "Invalid value"
                                : err.ErrorMessage))
                        .ToList();
                    var message = string.Join("; ", errors);
                    return new BadRequestObjectResult(ApiResponse<object>.Fail(message));
                };
            });
    }

    private static void ConfigureAuthentication(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((jwtBearerOptions, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                jwtBearerOptions.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwt.SecretKey))
                };

                jwtBearerOptions.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies[jwt.CookieName];
                        return Task.CompletedTask;
                    }
                };
            });
    }

    private static void ConfigureAuthorization(this WebApplicationBuilder builder)
        => builder.Services.AddAuthorization();
    #endregion

    // app configuration
    public static void ConfigureApp(this WebApplication app)
    {
        app.ConfigureExceptionHandler();
        app.ConfigureSwagger();
        app.ConfigureCors();
        app.ConfigureRateLimiter();

        app.ConfigureCookiePolicy();
        app.ConfigureAuthentication();
        app.ConfigureAuthorization();

        app.ConfigureControllers();
    }

    #region App Configurations
    private static void ConfigureExceptionHandler(this WebApplication app)
    {
        app.UseExceptionHandler(appBuilder => appBuilder.Run(async context =>
        {
            var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

            var (statusCode, message) = exception switch
            {
                KeyNotFoundException ex => (StatusCodes.Status404NotFound, ex.Message),
                UnauthorizedAccessException ex => (StatusCodes.Status401Unauthorized, ex.Message),
                ConflictException ex => (StatusCodes.Status409Conflict, ex.Message),
                ArgumentException ex => (StatusCodes.Status400BadRequest, ex.Message),
                _ => (StatusCodes.Status500InternalServerError, "Internal server error")
            };

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(message));
        }));
    }

    private static void ConfigureSwagger(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
    }

    private static void ConfigureCors(this WebApplication app)
        => app.UseCors("Dev");

    private static void ConfigureRateLimiter(this WebApplication app)
        => app.UseRateLimiter();

    private static void ConfigureAuthentication(this WebApplication app)
        => app.UseAuthentication();

    private static void ConfigureAuthorization(this WebApplication app)
        => app.UseAuthorization();

    private static void ConfigureCookiePolicy(this WebApplication app)
    {
        app.UseCookiePolicy(new CookiePolicyOptions
        {
            MinimumSameSitePolicy = SameSiteMode.Strict,
            Secure = CookieSecurePolicy.Always,
            HttpOnly = HttpOnlyPolicy.Always
        });
    }

    private static void ConfigureControllers(this WebApplication app)
        => app.MapControllers();
    #endregion
}