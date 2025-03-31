namespace SD.Nemo.WebAPI.Middlewares
{
    using System.Diagnostics;
    using System.IO;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;

    public class ResponseMetricsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ResponseMetricsMiddleware> _logger;

        public ResponseMetricsMiddleware(RequestDelegate next, ILogger<ResponseMetricsMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var originalBodyStream = context.Response.Body;

            try
            {
                using (var memoryStream = new MemoryStream())
                {
                    context.Response.Body = memoryStream;

                    await _next(context);

                    stopwatch.Stop();
                    var responseTime = stopwatch.ElapsedMilliseconds; // Response time in ms
                    var responseSize = memoryStream.Length; // Response size in bytes

                    // Log or store the metrics
                    _logger.LogInformation($"Response Time: {responseTime} ms, Response Size: {responseSize} bytes");

                    // Add to response headers
                    context.Response.Headers["X-Response-Time-ms"] = responseTime.ToString();
                    context.Response.Headers["X-Response-Size-bytes"] = responseSize.ToString();

                    memoryStream.Position = 0;
                    await memoryStream.CopyToAsync(originalBodyStream);
                }
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }
        }
    }

}
