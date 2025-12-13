using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SD.Nemo.WebAPI
{
    public class LeaveAccrualScheduler : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<LeaveAccrualScheduler> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromDays(1); // Check daily

        public LeaveAccrualScheduler(IServiceProvider serviceProvider, ILogger<LeaveAccrualScheduler> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("✅ Leave Accrual Scheduler Started.");

            // Run immediately on startup, then daily
            await ProcessLeaveAccrualAsync();

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Wait until next day at 2:00 AM
                    var now = DateTime.Now;
                    var nextRun = now.Date.AddDays(1).AddHours(2);
                    var delay = nextRun - now;

                    if (delay.TotalMilliseconds < 0)
                        delay = TimeSpan.FromHours(2); // If past 2 AM, run in 2 hours

                    _logger.LogInformation($"⏰ Next leave accrual run scheduled for: {nextRun:yyyy-MM-dd HH:mm:ss}");

                    await Task.Delay(delay, stoppingToken);

                    if (!stoppingToken.IsCancellationRequested)
                    {
                        await ProcessLeaveAccrualAsync();
                    }
                }
                catch (TaskCanceledException)
                {
                    _logger.LogInformation("🛑 Leave Accrual Scheduler stopped.");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error in Leave Accrual Scheduler");
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken); // Wait 1 hour before retry
                }
            }
        }

        private async Task ProcessLeaveAccrualAsync()
        {
            _logger.LogInformation("🔄 Starting leave accrual process...");

            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();
            var branchProbationSetting_DL = scope.ServiceProvider.GetRequiredService<IBranchProbationSetting_DL>();

            try
            {
                var today = DateTime.Today;
                var currentDay = today.Day;

                // Get all active leave types with accrual configured
                var leaveTypes = await dbContext.LeaveTypeMasters
                    .Where(lt => lt.Status == 1 && (lt.RegularLeaveAccrual > 0 || lt.ProbationLeaveAccrual > 0))
                    .ToListAsync();

                if (!leaveTypes.Any())
                {
                    _logger.LogInformation("ℹ️ No active leave types with accrual configured found.");
                    return;
                }

                // Get all active employees
                var employees = await dbContext.EmployeeBasicDetailes
                    .Where(e => e.Status == 1 && e.DateOfJoining.HasValue && e.DateOfExit == null)
                    .Include(e => e.CompanyBranch)
                    .ToListAsync();

                if (!employees.Any())
                {
                    _logger.LogInformation("ℹ️ No active employees found.");
                    return;
                }

                int processedCount = 0;
                int accrualCount = 0;

                foreach (var employee in employees)
                {
                    try
                    {
                        // Get probation setting for employee
                        var probationSetting = await branchProbationSetting_DL.GetBranchProbationSettingByCompanyBranchIdAsync(
                            employee.CompanyBranchId,
                            employee.DepartmentId,
                            employee.DesignationId);

                        // Determine if employee is on probation
                        bool isOnProbation = false;
                        if (probationSetting != null && probationSetting.IsProbationMandatory && employee.DateOfJoining.HasValue)
                        {
                            var probationEndDate = employee.DateOfJoining.Value.AddDays(probationSetting.ProbationPeriodDays);
                            isOnProbation = today < probationEndDate;

                            // Update IsOnProbation field
                            if (isOnProbation && employee.IsOnProbation == 0)
                            {
                                employee.IsOnProbation = 1;
                                dbContext.EmployeeBasicDetailes.Update(employee);
                            }
                            else if (!isOnProbation && employee.IsOnProbation == 1)
                            {
                                employee.IsOnProbation = 0;
                                dbContext.EmployeeBasicDetailes.Update(employee);
                            }
                        }

                        // Get active leave year for employee's company
                        var leaveYear = await dbContext.LeaveYears
                            .Where(ly => ly.CompanyId == employee.CompanyId && ly.Status == 1)
                            .OrderByDescending(ly => ly.LeaveyearStartDate)
                            .FirstOrDefaultAsync();

                        if (leaveYear == null)
                        {
                            _logger.LogWarning($"⚠️ No active leave year found for employee {employee.EmployeeCode} (Company: {employee.CompanyId})");
                            continue;
                        }

                        // Process each leave type
                        foreach (var leaveType in leaveTypes.Where(lt => lt.CompanyBranchId == null || lt.CompanyBranchId == employee.CompanyBranchId))
                        {
                            // Check if accrual should run today based on AccrualDay
                            if (leaveType.AccrualDay != currentDay)
                                continue;

                            // Determine accrual rate based on probation status
                            decimal accrualRate = isOnProbation ? leaveType.ProbationLeaveAccrual : leaveType.RegularLeaveAccrual;

                            if (accrualRate <= 0)
                                continue;

                            // Get or create employee leave detail
                            var leaveDetail = await dbContext.EmployeeleaveDetails
                                .FirstOrDefaultAsync(eld =>
                                    eld.EmployeeId == employee.EmployeeId &&
                                    eld.LeaveTypeMasterId == leaveType.LeaveTypeMasterId &&
                                    eld.LeaveYearId == leaveYear.LeaveYearId);

                            if (leaveDetail == null)
                            {
                                // Create new leave detail
                                leaveDetail = new EmployeeleaveDetail
                                {
                                    EmployeeleaveDetailID = Guid.NewGuid(),
                                    EmployeeId = employee.EmployeeId,
                                    LeaveTypeMasterId = leaveType.LeaveTypeMasterId,
                                    LeaveYearId = leaveYear.LeaveYearId,
                                    TotalEntitlement = 0,
                                    TotalEcumulated = 0,
                                    Availed = 0,
                                    TotalAvailable = 0,
                                    TotalApplied = 0,
                                    CreatedDate = DateTime.UtcNow,
                                    ModifiedDate = DateTime.UtcNow,
                                    CreatedBy = "System",
                                    ModifiedBy = "System"
                                };
                                dbContext.EmployeeleaveDetails.Add(leaveDetail);
                            }

                            // Calculate accrual for current period based on frequency
                            decimal accrualAmount = CalculateAccrualForPeriod(accrualRate, leaveType.AccrualFrequency, leaveType.AccrualDay, today);

                            if (accrualAmount > 0)
                            {
                                // Update accumulated leaves
                                leaveDetail.TotalEcumulated = (leaveDetail.TotalEcumulated ?? 0) + accrualAmount;
                                leaveDetail.TotalAvailable = (leaveDetail.TotalAvailable ?? 0) + accrualAmount;
                                leaveDetail.TotalEntitlement = (leaveDetail.TotalEntitlement ?? 0) + accrualAmount;
                                leaveDetail.ModifiedDate = DateTime.UtcNow;
                                leaveDetail.ModifiedBy = "System";

                                dbContext.EmployeeleaveDetails.Update(leaveDetail);
                                accrualCount++;

                                _logger.LogInformation(
                                    $"✅ Accrued {accrualAmount} days of {leaveType.LeaveTypeName} for employee {employee.EmployeeCode} " +
                                    $"(Probation: {isOnProbation}, Rate: {accrualRate}, Frequency: {leaveType.AccrualFrequency})");
                            }

                            processedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"❌ Error processing leave accrual for employee {employee.EmployeeCode}");
                    }
                }

                // Save all changes
                await dbContext.SaveChangesAsync();

                _logger.LogInformation(
                    $"✅ Leave accrual process completed. Processed: {processedCount} employee-leave combinations, " +
                    $"Accrued leaves: {accrualCount}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in ProcessLeaveAccrualAsync");
            }
        }

        private decimal CalculateAccrualForPeriod(decimal accrualRate, string frequency, int accrualDay, DateTime today)
        {
            if (accrualRate <= 0)
                return 0;

            // Calculate accrual for the current period only (not cumulative)
            switch (frequency.ToLower())
            {
                case "daily":
                    // Daily accrual - add the daily rate
                    return accrualRate;

                case "weekly":
                    // Weekly accrual - add the weekly rate (only on the accrual day)
                    if (today.DayOfWeek == DayOfWeek.Monday || accrualDay == (int)today.DayOfWeek)
                        return accrualRate;
                    return 0;

                case "monthly":
                    // Monthly accrual - add the monthly rate (only on the accrual day)
                    if (today.Day == accrualDay)
                        return accrualRate;
                    return 0;

                case "yearly":
                case "annual":
                    // Yearly accrual - add the yearly rate (only on the accrual day of the accrual month)
                    // Assuming accrualDay represents the day of the year or specific date
                    if (today.Day == accrualDay && today.Month == 1) // Typically accrues on Jan 1st or specified day
                        return accrualRate;
                    return 0;

                default:
                    _logger.LogWarning($"⚠️ Unknown accrual frequency: {frequency}. Using monthly calculation.");
                    // Default to monthly - only accrue on the specified day
                    if (today.Day == accrualDay)
                        return accrualRate;
                    return 0;
            }
        }
    }
}

