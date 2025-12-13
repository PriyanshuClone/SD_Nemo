using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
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
                var employees = await dbContext.EmployeeBasicDetails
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

                // Group employees by company for efficient leave year and carryforward processing
                var employeesByCompany = employees.GroupBy(e => e.CompanyId).ToList();
                var processedCarryForwardCompanies = new HashSet<Guid>();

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
                                dbContext.EmployeeBasicDetails.Update(employee);
                            }
                            else if (!isOnProbation && employee.IsOnProbation == 1)
                            {
                                employee.IsOnProbation = 0;
                                dbContext.EmployeeBasicDetails.Update(employee);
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

                        // Check if it's the start of a new leave year and handle carryforward (once per company)
                        if (!processedCarryForwardCompanies.Contains(employee.CompanyId) && IsNewLeaveYearStart(leaveYear, today))
                        {
                            var companyEmployees = employees.Where(e => e.CompanyId == employee.CompanyId).ToList();
                            await ProcessCarryForwardForCompanyAsync(dbContext, companyEmployees, leaveYear, leaveTypes);
                            processedCarryForwardCompanies.Add(employee.CompanyId);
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

        /// <summary>
        /// Checks if today is the start date of a new leave year
        /// </summary>
        private bool IsNewLeaveYearStart(LeaveYear leaveYear, DateTime today)
        {
            if (string.IsNullOrWhiteSpace(leaveYear.LeaveyearStartDate))
                return false;

            // Try to parse the start date
            if (DateTime.TryParse(leaveYear.LeaveyearStartDate, out DateTime startDate))
            {
                // Check if today matches the start date (same month and day)
                return today.Month == startDate.Month && today.Day == startDate.Day;
            }

            return false;
        }

        /// <summary>
        /// Processes carryforward of leaves from previous year to new year for all employees in a company
        /// </summary>
        private async Task ProcessCarryForwardForCompanyAsync(
            SD_NemoDbContext dbContext,
            List<EmployeeBasicDetail> employees,
            LeaveYear currentLeaveYear,
            List<LeaveTypeMaster> leaveTypes)
        {
            try
            {
                if (!employees.Any())
                    return;

                var companyId = employees.First().CompanyId;

                // Get previous leave year
                var previousLeaveYear = await dbContext.LeaveYears
                    .Where(ly => ly.CompanyId == companyId && 
                                 ly.Status == 1 && 
                                 ly.LeaveYearId != currentLeaveYear.LeaveYearId)
                    .OrderByDescending(ly => ly.LeaveyearStartDate)
                    .FirstOrDefaultAsync();

                if (previousLeaveYear == null)
                {
                    _logger.LogInformation($"ℹ️ No previous leave year found for company {companyId}. Skipping carryforward.");
                    return;
                }

                int totalCarryForwardCount = 0;

                foreach (var employee in employees)
                {
                    int employeeCarryForwardCount = 0;

                    foreach (var leaveType in leaveTypes.Where(lt => lt.CompanyBranchId == null || lt.CompanyBranchId == employee.CompanyBranchId))
                    {
                        // Skip if carryforward is not allowed (Carryforward = 0)
                        if (leaveType.Carryforward <= 0)
                            continue;

                        // Get previous year's leave detail
                        var prevLeaveDetail = await dbContext.EmployeeleaveDetails
                            .FirstOrDefaultAsync(eld =>
                                eld.EmployeeId == employee.EmployeeId &&
                                eld.LeaveTypeMasterId == leaveType.LeaveTypeMasterId &&
                                eld.LeaveYearId == previousLeaveYear.LeaveYearId);

                        if (prevLeaveDetail == null || (prevLeaveDetail.TotalAvailable ?? 0) <= 0)
                            continue;

                        // Calculate carryforward amount (limited by Carryforward value)
                        decimal availableBalance = prevLeaveDetail.TotalAvailable ?? 0;
                        decimal carryForwardAmount = Math.Min(availableBalance, leaveType.Carryforward);

                        if (carryForwardAmount <= 0)
                            continue;

                        // Check if carryforward already processed (avoid duplicates)
                        var existingCurrentLeaveDetail = await dbContext.EmployeeleaveDetails
                            .FirstOrDefaultAsync(eld =>
                                eld.EmployeeId == employee.EmployeeId &&
                                eld.LeaveTypeMasterId == leaveType.LeaveTypeMasterId &&
                                eld.LeaveYearId == currentLeaveYear.LeaveYearId);

                        // Only process if this is a new record or if carryforward hasn't been added yet
                        // (We check if TotalEntitlement is less than carryForwardAmount to avoid duplicate processing)
                        if (existingCurrentLeaveDetail != null && 
                            (existingCurrentLeaveDetail.TotalEntitlement ?? 0) >= carryForwardAmount)
                        {
                            // Carryforward already processed for this leave type
                            continue;
                        }

                        if (existingCurrentLeaveDetail == null)
                        {
                            // Create new leave detail with carryforward
                            var newLeaveDetail = new EmployeeleaveDetail
                            {
                                EmployeeleaveDetailID = Guid.NewGuid(),
                                EmployeeId = employee.EmployeeId,
                                LeaveTypeMasterId = leaveType.LeaveTypeMasterId,
                                LeaveYearId = currentLeaveYear.LeaveYearId,
                                TotalEntitlement = carryForwardAmount,
                                TotalEcumulated = 0,
                                Availed = 0,
                                TotalAvailable = carryForwardAmount,
                                TotalApplied = 0,
                                CreatedDate = DateTime.UtcNow,
                                ModifiedDate = DateTime.UtcNow,
                                CreatedBy = "System",
                                ModifiedBy = "System"
                            };
                            dbContext.EmployeeleaveDetails.Add(newLeaveDetail);
                        }
                        else
                        {
                            // Add carryforward to existing leave detail
                            existingCurrentLeaveDetail.TotalEntitlement = (existingCurrentLeaveDetail.TotalEntitlement ?? 0) + carryForwardAmount;
                            existingCurrentLeaveDetail.TotalAvailable = (existingCurrentLeaveDetail.TotalAvailable ?? 0) + carryForwardAmount;
                            existingCurrentLeaveDetail.ModifiedDate = DateTime.UtcNow;
                            existingCurrentLeaveDetail.ModifiedBy = "System";
                            dbContext.EmployeeleaveDetails.Update(existingCurrentLeaveDetail);
                        }

                        employeeCarryForwardCount++;
                        totalCarryForwardCount++;

                        _logger.LogInformation(
                            $"✅ Carried forward {carryForwardAmount} days of {leaveType.LeaveTypeName} " +
                            $"for employee {employee.EmployeeCode} from previous year " +
                            $"(Available: {availableBalance}, Max Carryforward: {leaveType.Carryforward})");
                    }

                    if (employeeCarryForwardCount > 0)
                    {
                        _logger.LogInformation(
                            $"✅ Carryforward completed for employee {employee.EmployeeCode}. " +
                            $"Carried forward {employeeCarryForwardCount} leave type(s).");
                    }
                }

                if (totalCarryForwardCount > 0)
                {
                    await dbContext.SaveChangesAsync();
                    _logger.LogInformation(
                        $"✅ Company-wide carryforward completed. " +
                        $"Total {totalCarryForwardCount} carryforward operation(s) processed for {employees.Count} employee(s).");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Error processing carryforward for company");
            }
        }
    }
}

