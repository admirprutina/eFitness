using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using EFitness.Application.Abstractions.Security;
using EFitness.Application.Common.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EFitness.API.Middleware
{
    public sealed class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RateLimitingMiddleware> _logger;
        private readonly IRateLimiter _rateLimiter;
        private readonly RateLimitingOptions _options;

        public RateLimitingMiddleware( RequestDelegate next, ILogger<RateLimitingMiddleware> logger, IRateLimiter rateLimiter, IOptions<RateLimitingOptions> options)
        {
            _next = next;
            _logger = logger;
            _rateLimiter = rateLimiter;
            _options = options.Value;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant() ?? "";

            if (path.StartsWith("/uploads/") || path.StartsWith("/swagger") || path.StartsWith("/favicon"))
            {
                await _next(context);
                return;
            }

            var rule = _options.Rules.FirstOrDefault(r => string.Equals(r.Endpoint, path, StringComparison.OrdinalIgnoreCase));

            int limit;
            TimeSpan window;

            if (rule is not null)
            {
                limit = rule.Limit;
                window = TimeSpan.FromSeconds(rule.WindowSeconds);
            }
            else
            {
                limit = _options.GlobalLimit;
                window = TimeSpan.FromSeconds(_options.GlobalWindowSeconds);
            }

            if (limit <= 0 || window <= TimeSpan.Zero)
            {
                await _next(context);
                return;
            }

            var clientKey = BuildClientKey(context, path);

            var allowed = _rateLimiter.TryConsume(clientKey, limit, window);

            if (!allowed)
            {
                _logger.LogWarning("Rate limit exceeded for key {Key} on path {Path}. Limit={Limit}, Window={WindowSeconds}s", clientKey, path, limit, window.TotalSeconds);

                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.Response.WriteAsync("Too many requests. Please try again later.");
                return;
            }

            await _next(context);
        }

        private static string BuildClientKey(HttpContext context, string path)
        {
            if (context.User?.Identity?.IsAuthenticated == true)
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? context.User.FindFirstValue("sub")
                             ?? "unknown-user";

                return $"user:{userId}:{path}";
            }

            var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown-ip";
            return $"ip:{ip}:{path}";
        }
    }
}
