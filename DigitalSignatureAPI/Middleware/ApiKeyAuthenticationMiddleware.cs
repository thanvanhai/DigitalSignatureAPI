using System.Security.Claims;

namespace DigitalSignatureAPI.Middleware
{
    public class ApiKeyAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public ApiKeyAuthenticationMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                if (!context.Request.Headers.TryGetValue("X-API-Key", out var extractedApiKey))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsJsonAsync(new { success = false, message = "API Key missing" });
                    return;
                }

                var apiKey = _configuration.GetValue<string>("ApiKey");
                if (!apiKey.Equals(extractedApiKey))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsJsonAsync(new { success = false, message = "Invalid API Key" });
                    return;
                }

                // Extract user ID from header (Laravel will send this)
                if (context.Request.Headers.TryGetValue("X-User-Id", out var userIdHeader))
                {
                    if (int.TryParse(userIdHeader, out var userId))
                    {
                        var claims = new[]
                        {
                            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                            new Claim("UserId", userId.ToString())
                        };
                        var identity = new ClaimsIdentity(claims, "ApiKey");
                        var principal = new ClaimsPrincipal(identity);
                        context.User = principal;
                    }
                }
            }

            await _next(context);
        }
    }

    public static class ApiKeyAuthenticationMiddlewareExtensions
    {
        public static IApplicationBuilder UseApiKeyAuthentication(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ApiKeyAuthenticationMiddleware>();
        }
    }
}
