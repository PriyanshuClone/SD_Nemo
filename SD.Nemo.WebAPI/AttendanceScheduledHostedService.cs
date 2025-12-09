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


        //protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        //{
        //    _logger.LogInformation("✅ Attendance Scheduler Started.");

        //    while (!stoppingToken.IsCancellationRequested)
        //    {
        //        try
        //        {
        //            var now = DateTime.Now;
        //            var nextRunTime = GetNextRunTime(now);

        //            var timeToNextRun = nextRunTime - now;
        //            _logger.LogInformation($"⏰ Current time: {now:HH:mm:ss} | Next run: {nextRunTime:HH:mm:ss} | Waiting: {timeToNextRun.TotalMinutes:F1} min");

        //            //await Task.Delay(delay, stoppingToken); // sleep until exact time
        //            //await RunAttendanceEvaluationAsync();
        //            if (Math.Abs((nextRunTime - now).TotalMinutes) < 1)
        //            {
        //                _logger.LogInformation($"🚀 Triggering attendance evaluation at {DateTime.Now}");
        //                await RunAttendanceEvaluationAsync();
        //                await RunArchiveEmployeeContactsAsync();
        //                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        //            }
        //            else
        //            {
        //                // Wait one minute before checking again
        //                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        //            }
        //        }
        //        catch (TaskCanceledException)
        //        {
        //            // triggered on shutdown
        //            _logger.LogInformation("🛑 Scheduler stopped.");

        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(ex, "Error in AttendanceScheduledHostedService");
        //            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // wait before retry
        //        }
        //    }
        //}


        //protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        //{
        //    _logger.LogInformation("✅ Attendance Scheduler Started.");

        //    while (!stoppingToken.IsCancellationRequested)
        //    {
        //        try
        //        {
        //            var now = DateTime.Now;
        //            var nextRunTime = GetNextRunTime(now);
        //            var timeToNextRun = nextRunTime - now;

        //            _logger.LogInformation(
        //                $"⏰ Current time: {now:HH:mm:ss} | Next run: {nextRunTime:HH:mm:ss} | Waiting: {timeToNextRun.TotalMinutes:F1} min");

        //            // Check if current time matches the scheduled run time (within 1 minute window)
        //            if ((nextRunTime - now).TotalMinutes <= 1)
        //            {
        //                _logger.LogInformation($"🚀 Starting scheduled tasks at {DateTime.Now:HH:mm:ss}");

        //                // Run attendance evaluation
        //                _logger.LogInformation("➡ Running attendance evaluation...");
        //                await RunAttendanceEvaluationAsync();
        //                _logger.LogInformation("✅ Attendance evaluation completed.");



        //                // Run archival
        //                _logger.LogInformation("➡ Running employee contact archival...");
        //                await RunArchiveEmployeeContactsAsync();
        //                _logger.LogInformation("✅ Employee contact archival completed.");

        //                // Wait 1 minute before next cycle to avoid duplicate triggers
        //                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        //            }
        //            else
        //            {
        //                // Check again after 1 minute
        //                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        //            }
        //        }
        //        catch (TaskCanceledException)
        //        {
        //            _logger.LogInformation("🛑 Scheduler stopped.");
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(ex, "❌ Error in AttendanceScheduledHostedService");
        //            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        //        }
        //    }
        //}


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

                    _logger.LogInformation(
                        $"⏰ Current time: {now:HH:mm:ss} | Next run: {nextRunTime:HH:mm:ss} | Waiting: {timeToNextRun.TotalMinutes:F1} min");

                    if ((nextRunTime - now).TotalMinutes <= 1)
                    {
                        _logger.LogInformation($" Starting scheduled tasks at {DateTime.Now:HH:mm:ss}");

                       
                        try
                        {
                            _logger.LogInformation("➡ Running attendance evaluation...");
                            await RunAttendanceEvaluationAsync();
                            _logger.LogInformation(" Attendance evaluation completed.");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Attendance evaluation failed, continuing with archival.");
                        }

                  
                        try
                        {
                            _logger.LogInformation(" Running employee contact archival...");
                            await RunArchiveEmployeeContactsAsync();
                            _logger.LogInformation(" Employee contact archival completed.");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, " Employee contact archival failed.");
                        }

                        try
                        {
                            _logger.LogInformation("➡ Running employee attendence archival...");
                            await RunArchiveEmployeeAttendencesAsync();
                            _logger.LogInformation(" Employee attendence archival completed.");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, " Employee contact archival failed.");
                        }

                        try
                        {
                            _logger.LogInformation("Running employee movement archival...");
                            await RunArchiveEmployeeMovementAsync();
                            _logger.LogInformation(" Employee movement archival completed.");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, " Employee contact archival failed.");
                        }

                        try
                        {
                            _logger.LogInformation("Running employee ctc archival...");
                            await RunArchiveEmployeeCtcAsync();
                            _logger.LogInformation(" Employee ctc archival completed.");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, " Employee contact archival failed.");
                        }


                        try
                        {
                            _logger.LogInformation("Running employee ctcdetails archival...");
                            await RunArchiveEmployeeCtcdetailsAsync();
                            _logger.LogInformation(" Employee ctcdetails archival completed.");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, " Employee contact archival failed.");
                        }
                        
                        try
                        {
                            _logger.LogInformation("Running employee ctcdetails archival...");
                            await RunArchiveEmployeeSalaryAsync();
                            _logger.LogInformation(" Employee ctcdetails archival completed.");
                        }

                        catch (Exception ex)
                        {
                            _logger.LogError(ex, " Employee contact archival failed.");
                        }
                        
                        try
                        {
                            _logger.LogInformation("Running employee ctcdetails archival...");
                            await RunArchiveEmployeeSalarydetailsAsync();
                            _logger.LogInformation(" Employee ctcdetails archival completed.");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, " Employee contact archival failed.");
                        }





                        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                    }
                    else
                    {
                        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                    }
                }
                catch (TaskCanceledException)
                {
                    _logger.LogInformation(" Scheduler stopped.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, " Unexpected error in AttendanceScheduledHostedService loop.");
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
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
                        //var result = await attendanceBL.EvaluateAttendance(
                        //   new List<Guid> { shift.ShiftID },
                        //       DateTime.Today);


                        _logger.LogInformation($"✅ Attendance evaluated for shift {shift.ShiftID}, records: {result.Count}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"❌ Error evaluating shift {shift.ShiftID} for tenant {tenant}");
                    }
                }

            }
        }
        private async Task RunArchiveEmployeeContactsAsync()
        {
            _logger.LogInformation(" Entered RunArchiveEmployeeContactsAsync()");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var employeeBL = scope.ServiceProvider.GetRequiredService<IEmployeeService_BL>();
                var dbContext = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();

                _logger.LogInformation(" Checking for old data to archive (EmployeeContacts)...");

                var retentionSetting = await dbContext.DataRetentionSettings
                    .FirstOrDefaultAsync(x => x.TableName == "EmployeeContactDetailes");

                var retentionYears = retentionSetting?.RetentionYears ?? 3;
                var cutoffDate = DateTime.UtcNow.AddYears(-retentionYears);

                _logger.LogInformation($" Retention: {retentionYears} years | Archiving data older than {cutoffDate:yyyy-MM-dd}");

                await employeeBL.ArchiveOldContactsAsync();

                _logger.LogInformation(" Archival process completed successfully.");
            }
          catch (Exception ex)
            {
                _logger.LogError(ex, " Error while archiving old employee contacts");
            }
        }
        private async Task RunArchiveEmployeeAttendencesAsync()
        {
            _logger.LogInformation(" Entered RunArchiveEmployeeAttendenceAsync()");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var employeeBL = scope.ServiceProvider.GetRequiredService<IEmployeeAttendance_BL>();
                var dbContext = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();

                _logger.LogInformation(" Checking for old data to archive (EmployeeAttendence)...");

                var retentionSetting = await dbContext.DataRetentionSettings
                    .FirstOrDefaultAsync(x => x.TableName == "EmployeeAttendances");

                var retentionYears = retentionSetting?.RetentionYears ?? 3;
                var cutoffDate = DateTime.UtcNow.AddYears(-retentionYears);

                _logger.LogInformation($" Retention: {retentionYears} years | Archiving data older than {cutoffDate:yyyy-MM-dd}");

                await employeeBL.ArchiveOldAttendancesAsync();

                _logger.LogInformation("Archival process completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while archiving old employee Attendence");
            }
        }

        private async Task RunArchiveEmployeeMovementAsync()
        {
            _logger.LogInformation(" Entered RunArchiveEmployeemovementAsync()");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var employeeBL = scope.ServiceProvider.GetRequiredService<IAttendenceSource_BL>();
                var dbContext = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();

                _logger.LogInformation(" Checking for old data to archive (Employeemovement)...");

                var retentionSetting = await dbContext.DataRetentionSettings
                    .FirstOrDefaultAsync(x => x.TableName == "EmployeeMovements");

                var retentionYears = retentionSetting?.RetentionYears ?? 3;
                var cutoffDate = DateTime.UtcNow.AddYears(-retentionYears);

                _logger.LogInformation($" Retention: {retentionYears} years | Archiving data older than {cutoffDate:yyyy-MM-dd}");

                await employeeBL.ArchiveOldMovementAsync();

                _logger.LogInformation("Archival process completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while archiving old employee movement");
            }
        }

        private async Task RunArchiveEmployeeCtcAsync()
        {
            _logger.LogInformation(" Entered RunArchiveEmployeeCtcAsync()");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var employeeBL = scope.ServiceProvider.GetRequiredService<IPayRoll_BL>();
                var dbContext = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();

                _logger.LogInformation(" Checking for old data to archive (Employeectc)...");

                var retentionSetting = await dbContext.DataRetentionSettings
                    .FirstOrDefaultAsync(x => x.TableName == "EmployeeCtcs");

                var retentionYears = retentionSetting?.RetentionYears ?? 3;
                var cutoffDate = DateTime.UtcNow.AddYears(-retentionYears);

                _logger.LogInformation($" Retention: {retentionYears} years | Archiving data older than {cutoffDate:yyyy-MM-dd}");

                await employeeBL.ArchiveOldCtcAsync();

                _logger.LogInformation("Archival process completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while archiving old employee movement");
            }
        }

        private async Task RunArchiveEmployeeCtcdetailsAsync()
        {
            _logger.LogInformation(" Entered RunArchiveEmployeeCtcAsync()");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var employeeBL = scope.ServiceProvider.GetRequiredService<IPayRoll_BL>();
                var dbContext = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();

                _logger.LogInformation(" Checking for old data to archive (Employeectcdetail)...");

                var retentionSetting = await dbContext.DataRetentionSettings
                    .FirstOrDefaultAsync(x => x.TableName == "EmployeeCtcDetails");

                var retentionYears = retentionSetting?.RetentionYears ?? 3;
                var cutoffDate = DateTime.UtcNow.AddYears(-retentionYears);

                _logger.LogInformation($" Retention: {retentionYears} years | Archiving data older than {cutoffDate:yyyy-MM-dd}");

                await employeeBL.ArchiveOldCtcdetailsAsync();

                _logger.LogInformation("Archival process completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while archiving old employee movement");
            }
        }

        private async Task RunArchiveEmployeeSalaryAsync()
        {
            _logger.LogInformation(" Entered RunArchiveEmployeeCtcAsync()");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var employeeBL = scope.ServiceProvider.GetRequiredService<IPayRoll_BL>();
                var dbContext = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();

                _logger.LogInformation(" Checking for old data to archive (Employeesalary)...");

                var retentionSetting = await dbContext.DataRetentionSettings
                    .FirstOrDefaultAsync(x => x.TableName == "Salaries");

                var retentionYears = retentionSetting?.RetentionYears ?? 3;
                var cutoffDate = DateTime.UtcNow.AddYears(-retentionYears);

                _logger.LogInformation($" Retention: {retentionYears} years | Archiving data older than {cutoffDate:yyyy-MM-dd}");

                await employeeBL.ArchiveOldSalaryAsync();

                _logger.LogInformation("Archival process completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while archiving old employee movement");
            }
        }

        private async Task RunArchiveEmployeeSalarydetailsAsync()
        {
            _logger.LogInformation(" Entered RunArchiveEmployeeCtcAsync()");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var employeeBL = scope.ServiceProvider.GetRequiredService<IPayRoll_BL>();
                var dbContext = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();

                _logger.LogInformation(" Checking for old data to archive (Salarydetails)...");

                var retentionSetting = await dbContext.DataRetentionSettings
                    .FirstOrDefaultAsync(x => x.TableName == "SalaryDetails");

                var retentionYears = retentionSetting?.RetentionYears ?? 3;
                var cutoffDate = DateTime.UtcNow.AddYears(-retentionYears);

                _logger.LogInformation($" Retention: {retentionYears} years | Archiving data older than {cutoffDate:yyyy-MM-dd}");

                await employeeBL.ArchiveOldSalarydetailsAsync();

                _logger.LogInformation("Archival process completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while archiving old employee movement");
            }
        }

    }
}
