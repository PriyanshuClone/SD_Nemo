using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace SD.Nemo.WebAPI.Global_handling
{
    public class ResponseTimeMiddleware
    {
        private readonly RequestDelegate _next;

        public ResponseTimeMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Start stopwatch
            var stopwatch = Stopwatch.StartNew();

            // Execute the request pipeline
            await _next(context);

            // Stop stopwatch when response is ready
            stopwatch.Stop();

            // Add response time to the response headers
            context.Response.Headers["X-Response-Time"] = $"{stopwatch.ElapsedMilliseconds} ms";
        }
    }
}
