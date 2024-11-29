using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog.Events;
using Serilog;


namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class A_TracingController : ControllerBase
    {
        private static bool _isTracingEnabled = false;


        [HttpPost("trace")]

        public IActionResult SetTrace([FromBody] int traceStatus)
        {
            if (traceStatus == 1 && !_isTracingEnabled)
            {
                _isTracingEnabled = true;
                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Verbose()
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .Enrich.FromLogContext()
                    .WriteTo.File(@"D:\Logs\myapp.txt", rollingInterval: RollingInterval.Minute)
                    .WriteTo.File("Logs/myapp.txt", rollingInterval: RollingInterval.Minute)
                    .CreateLogger();
                return Ok(new { success = true, message = "Tracing enabled changed" });
            }
            else if (traceStatus == 0 && _isTracingEnabled)
            {
                _isTracingEnabled = false;
                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Fatal()
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .Enrich.FromLogContext()
                    .CreateLogger();
                return Ok(new { success = true, message = "Tracing is disabled" });

            }
            else if (traceStatus == 1 && _isTracingEnabled)
            {
                return Ok("Tracing is already enabled.");
            }
            else if (traceStatus == 0 && !_isTracingEnabled)
            {
                return Ok("Tracing is already disabled.");
            }
            else
            {
                return BadRequest("Invalid status. Use 1 to enable and 0 to disable tracing.");
            }
        }
        public static bool IsTracingEnabled()
        {
            return _isTracingEnabled;
        }


        [HttpGet("TracefileList")]
        public IActionResult GetFileList()
        {
            try
            {
                var logDirectoryPath = @"D:\Logs\";
                string baseUrl = "http://localhost:44378/logs/";

                //if (!Directory.Exists(logDirectoryPath))
                //{
                //    return NotFound("Log directory not found.");
                //}

                var logFiles = Directory.GetFiles(logDirectoryPath, "*.txt");

                if (logFiles.Length == 0)
                {
                    return NotFound("No files found in the directory.");
                }

                var fileList = logFiles.Select((filePath, index) => new
                {
                    Position = index + 1,
                    Name = Path.GetFileName(filePath),
                    FileUrl = baseUrl + Path.GetFileName(filePath)
                }).ToList();

                return Ok(fileList);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving file list.");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
