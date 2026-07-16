using Microsoft.Extensions.Caching.Distributed;

namespace Arenio.WebAPI.Middlewares
{
    public class TokenBlacklistMiddleware
    {
        private readonly RequestDelegate _next;

        public TokenBlacklistMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IDistributedCache cache)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (!string.IsNullOrEmpty(token))
            {
                var isBlacklisted = await cache.GetStringAsync($"blacklist_{token}");
                if (!string.IsNullOrEmpty(isBlacklisted))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Token invalid");
                    return;
                }
            }

            await _next(context);
        }
    }
}
