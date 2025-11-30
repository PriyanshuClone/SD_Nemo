using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Agent
{
    /// <summary>
    /// Middleware to protect Agent API from external direct access
    /// Only allows requests from internal Angular app
    /// </summary>
    public class AgentMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AgentMiddleware> _logger;
        private readonly string[] _allowedOrigins;

        public AgentMiddleware(
            RequestDelegate next,
            ILogger<AgentMiddleware> logger,
            IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _allowedOrigins = configuration.GetSection("AllowedOrigins").Get<string[]>() 
                ?? new[] { "https://localhost:4200", "https://yourdomain.com" };
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Only apply to /api/Agent routes
            if (context.Request.Path.StartsWithSegments("/api/Agent"))
            {
                // Check origin
                var origin = context.Request.Headers["Origin"].ToString();
                var referer = context.Request.Headers["Referer"].ToString();

                // Allow if origin is in whitelist or referer matches
                var isAllowed = _allowedOrigins.Any(o => 
                    origin.Contains(o) || referer.Contains(o));

                // Also allow if request comes from same host (internal)
                if (!isAllowed && !string.IsNullOrEmpty(referer))
                {
                    var requestHost = context.Request.Host.Value;
                    if (referer.Contains(requestHost))
                    {
                        isAllowed = true;
                    }
                }

                if (!isAllowed)
                {
                    _logger.LogWarning(
                        "Blocked external access to Agent API from {Origin}",
                        origin);
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync("Forbidden: Direct external access not allowed");
                    return;
                }

                // Additional security: Check for Admin role
                if (context.User.Identity?.IsAuthenticated == true)
                {
                    var isAdmin = context.User.IsInRole("Admin");
                    if (!isAdmin && context.Request.Path.StartsWithSegments("/api/Agent/execute"))
                    {
                        _logger.LogWarning(
                            "Blocked non-admin access attempt from {User}",
                            context.User.Identity.Name);
                        context.Response.StatusCode = 403;
                        await context.Response.WriteAsync("Forbidden: Admin role required");
                        return;
                    }
                }
            }

            await _next(context);
        }
    }

    public static class AgentMiddlewareExtensions
    {
        public static IApplicationBuilder UseAgentMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AgentMiddleware>();
        }
    }
}

