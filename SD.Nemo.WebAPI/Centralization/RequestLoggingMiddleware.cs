using Microsoft.Extensions.Configuration;
using SD.Nemo.WebAPI.Controllers;
using Serilog;
using System.Diagnostics;

namespace SD.Nemo.WebAPI.Centralization
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        //added newCode for timeout
        private readonly int _slowApiThresholdMs;
        private readonly int _maxExecutionTimeMs;


        public RequestLoggingMiddleware(RequestDelegate next , IConfiguration configuration)
        {
                _next = next;
            _slowApiThresholdMs = configuration.GetValue<int>("Tracing:SlowAPIThresholdMs", 2000);
            _maxExecutionTimeMs = 180000;

        }
          //tracing globally/
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();


            try
            {
                if (A_TracingController.IsTracingEnabled())
                {
                    Log.Information("Received {Method} request for {Path}", context.Request.Method, context.Request.Path);
                }

                await _next(context);

                stopwatch.Stop();

                if (A_TracingController.IsTracingEnabled())
                {
                    Log.Information("Response for {Path} with status code {StatusCode} in {ElapsedMilliseconds} ms",
                        context.Request.Path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
                }

                if (stopwatch.ElapsedMilliseconds > _slowApiThresholdMs)
                {
                    Log.Warning("Slow API Detected: {Path} took {ElapsedMilliseconds}ms",
                        context.Request.Path, stopwatch.ElapsedMilliseconds);
                }

                if (stopwatch.ElapsedMilliseconds > _maxExecutionTimeMs)
                {
                    Log.Error("Timeout API Detected: {Path} took more than 3 minutes to execute ({ElapsedMilliseconds}ms).",
                        context.Request.Path, stopwatch.ElapsedMilliseconds);
                }

            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                var elapsedMs = stopwatch.ElapsedMilliseconds;
                Log.Error("Request {Method} {Path} timed out after {ElapsedMilliseconds}ms. Error: {Message}",
                    context.Request.Method,
                    context.Request.Path,
                    elapsedMs,
                    ex.Message);
                throw;

            }
        }
    }
}
