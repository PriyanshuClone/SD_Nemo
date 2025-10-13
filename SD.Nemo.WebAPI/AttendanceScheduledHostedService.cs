using Google;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using System.Net.Http.Headers;
using SD.Nemo.BAL.IService;


namespace SD.Nemo.WebAPI
{
    public class AttendanceScheduledHostedService : BackgroundService
    {
        
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AttendanceScheduledHostedService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly TimeSpan[] _runTimes;



        public AttendanceScheduledHostedService(IServiceProvider serviceProvider,
                                                ILogger<AttendanceScheduledHostedService> logger,
                                                IConfiguration configuration,
                                                IHttpClientFactory httpClientFactory)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;

            var times = _configuration.GetSection("AttendanceScheduler:RunTimes").Get<string[]>();

            _runTimes = times != null && times.Length > 0
                ? times.Select(TimeSpan.Parse).ToArray()
                : new[] { new TimeSpan(14, 00, 0), new TimeSpan(22, 30, 0) }; // Default times
            _logger.LogInformation($"📅 Using run times: {string.Join(", ", _runTimes.Select(t => t.ToString(@"hh\:mm")))}");

        }

        
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("✅ Attendance Scheduler Started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.Now;
                    var nextRunTime = GetNextRunTime(now);

                    var timeToNextRun = nextRunTime - now;
                    _logger.LogInformation($"⏰ Current time: {now:HH:mm:ss} | Next run: {nextRunTime:HH:mm:ss} | Waiting: {timeToNextRun.TotalMinutes:F1} min");

                    //await Task.Delay(delay, stoppingToken); // sleep until exact time
                    //await RunAttendanceEvaluationAsync();
                    if (Math.Abs((nextRunTime - now).TotalMinutes) < 1)
                    {
                        _logger.LogInformation($"🚀 Triggering attendance evaluation at {DateTime.Now}");
                        await RunAttendanceEvaluationAsync();
                        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                    }
                    else
                    {
                        // Wait one minute before checking again
                        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                    }
                }
                catch (TaskCanceledException)
                {
                    // triggered on shutdown
                    _logger.LogInformation("🛑 Scheduler stopped.");

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in AttendanceScheduledHostedService");
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // wait before retry
                }
            }
        }

        private DateTime GetNextRunTime(DateTime now)
        {
    //        var runTimes = new[]
    //        {
    //    new TimeSpan(11, 30, 0),
    //    new TimeSpan(22, 30, 0)
    //};

            var todayRunTimes = _runTimes.Select(t => now.Date + t).OrderBy(t => t).ToList();
            var next = todayRunTimes.FirstOrDefault(t => t > now);

            if (next == default)
                next = now.Date.AddDays(1) + _runTimes.First();

            return next;
        }

        private async Task RunAttendanceEvaluationAsync()
        {

            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();
            var attendanceBL = scope.ServiceProvider.GetRequiredService<IAttendenceSource_BL>(); // inject your business layer

            var tenants = await dbContext.Employees
                .Select(e => e.TenantSchema)
                .Distinct()
                .ToListAsync();

            foreach (var tenant in tenants)
            {
                _logger.LogInformation($"Processing tenant: {tenant}");

                var shifts = await dbContext.Shifts
                    .FromSqlRaw($"SELECT * FROM [{tenant}].[Shifts]")
                    .ToListAsync();

                foreach (var shift in shifts)
                {
                    _logger.LogInformation($"Evaluating attendance for ShiftID: {shift.ShiftID} (Tenant: {tenant})");

                    try
                   {
                        var result = await attendanceBL.EvaluateAttendance(shift.ShiftID, DateTime.Today);

                        _logger.LogInformation($"✅ Attendance evaluated for shift {shift.ShiftID}, records: {result.Count}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"❌ Error evaluating shift {shift.ShiftID} for tenant {tenant}");
                    }
                }
            }

           
        }
    }
}
