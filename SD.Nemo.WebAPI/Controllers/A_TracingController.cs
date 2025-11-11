using Microsoft.AspNetCore.Mvc;
using Serilog.Events;
using Serilog;
using Microsoft.AspNetCore.Authorization;


namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class A_TracingController : ControllerBase
    {
        private static bool _isTracingEnabled = false;

        private readonly IWebHostEnvironment _env;
        public A_TracingController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpPost("trace")]

        public IActionResult SetTrace([FromBody] int traceStatus)
        {

            string parentDirectory = Directory.GetParent(_env.ContentRootPath)?.Parent?.FullName
                         ?? Directory.GetParent(_env.ContentRootPath)?.FullName
                         ?? _env.ContentRootPath;
            string logDirectoryPath = Path.Combine(parentDirectory, "Trace");

            if (!Directory.Exists(logDirectoryPath))
            {
                Directory.CreateDirectory(logDirectoryPath); 
            }
            if (traceStatus == 1 && !_isTracingEnabled)
            {
                _isTracingEnabled = true;
                Log.Logger = new LoggerConfiguration()
                      .MinimumLevel.Verbose()
                       .Filter.ByExcluding(logEvent =>
                       logEvent.Level == LogEventLevel.Debug 
                         )
                        .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Model.Validation", LogEventLevel.Error)
                    .Enrich.FromLogContext()
                    //.WriteTo.File(Path.Combine(logDirectoryPath, "myapp.txt"), rollingInterval: RollingInterval.Minute)
                    .WriteTo.File(
                        path: GetFilePath(logDirectoryPath), 
                        rollingInterval: RollingInterval.Infinite, 
                        retainedFileCountLimit: 10
                    )
                    //.WriteTo.File(@"D:\Logs\myapp.txt", rollingInterval: RollingInterval.Minute)

                    .CreateLogger();

                return Ok(new { success = true, message = "Tracing enabled changed" });
            }
            else if (traceStatus == 0 && _isTracingEnabled)
            {
                _isTracingEnabled = false;
                //Log.Logger = new LoggerConfiguration()
                //    .MinimumLevel.Fatal()
                //    //.MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                //    .Enrich.FromLogContext()
                //    .CreateLogger();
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
                ////var logDirectoryPath = @"D:\Logs\";
                //string logDirectoryPath = Path.Combine(_env.ContentRootPath, "Trace");

                //string baseUrl = "http://localhost:7230/trace/";

                string parentDirectory = Directory.GetParent(_env.ContentRootPath)?.Parent?.FullName
                        ?? Directory.GetParent(_env.ContentRootPath)?.FullName
                        ?? _env.ContentRootPath;
                string logDirectoryPath = Path.Combine(parentDirectory, "Trace");

                if (!Directory.Exists(logDirectoryPath))
                {
                    return NotFound("Log directory not found.");
                }

                var logFiles = Directory.GetFiles(logDirectoryPath, "*.txt");

                if (logFiles.Length == 0)
                {
                    return NotFound("No files found in the directory.");
                }
                //added dynamic create url
                string baseUrl = $"{Request.Scheme}://{Request.Host}/trace/";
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

        private static string GetFilePath(string logDirectoryPath)
        {
            var currentTime = DateTime.Now;
            var roundedTime = new DateTime(currentTime.Year, currentTime.Month, currentTime.Day,
                              currentTime.Hour, (currentTime.Minute / 15) * 15, 0);

            return Path.Combine(logDirectoryPath, $"myapp-{roundedTime:yyyyMMdd-HHmm}.txt");
        }
      
    }
}
