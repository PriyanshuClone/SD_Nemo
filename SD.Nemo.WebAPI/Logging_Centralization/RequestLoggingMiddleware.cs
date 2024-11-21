using SD.Nemo.WebAPI.Controllers;
using Serilog;
using System.Diagnostics;

namespace SD.Nemo.WebAPI.Logging_Centralization
{
    public class RequestLoggingMiddleware
    {
       
            private readonly RequestDelegate _next;

            public RequestLoggingMiddleware(RequestDelegate next)
            {
                         _next = next;
            }
            ///tracing globally/
            public async Task InvokeAsync(HttpContext context)
            {
                var stopwatch = Stopwatch.StartNew();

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
            }
        }

    }

