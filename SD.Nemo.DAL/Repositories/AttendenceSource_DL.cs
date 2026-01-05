using EFCore.BulkExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Newtonsoft.Json.Linq;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using Serilog;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace SD.Nemo.DAL.Repositories
{
    public class AttendenceSource_DL : IAttendenceSource_DL
    {
        private readonly SD_NemoDbContext _context;

        public AttendenceSource_DL(SD_NemoDbContext context)
        {
            _context = context;
        }


        public async Task AddAttendenceAsync(AttendenceSource attendence)
        {
            Log.Information("Entering AddAttendenceAsync in DAL: {@AttendenceSource}", attendence);
            await _context.AttendenceSources.AddAsync(attendence);
            await _context.SaveChangesAsync();
            Log.Information("Exiting AddAttendenceAsync in DAL", attendence);

        }


        public async Task<AttendenceSource> GetByNameAsync(string name)
        {

            var unique = await _context.AttendenceSources
                .FirstOrDefaultAsync(a => a.Name == name);
            return unique;
        }

        public async Task DeleteAttendenceAsync(Guid id)
        {
            var attendence = await _context.AttendenceSources.FindAsync(id);
            if (attendence != null)
            {
                _context.AttendenceSources.Remove(attendence);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<AttendenceSource> GetAttendenceByIdAsync(Guid id)
        {
            var data = await _context.AttendenceSources
                                     .Include(a => a.CompanyBranch)
                                     .FirstOrDefaultAsync(a => a.SourceID == id);

            return data;
        }


        public async Task<IEnumerable<AttendenceSource>> GetAttendencesAsync()
        {
            Log.Information("Entering GetAttendencesAsync in DAL to fetch data from the database.");

            var data = await _context.AttendenceSources
                                     .AsNoTracking()
                                     .Include(a => a.CompanyBranch)
                                     .OrderBy(a => a.Name)
                                     .ToListAsync();

            Log.Information("Successfully retrieved {Count} attendance sources from repository.", data.Count);

            Log.Information("Exiting GetAttendencesAsync in DAL.");

            return data;
        }


        //public async Task UpdateAttendenceAsync(AttendenceSource attendence)
        //{
        //    _context.AttendenceSources.Update(attendence);
        //    await _context.SaveChangesAsync();
        //}



        public async Task UpdateAttendenceAsync(AttendenceSource attendence)
        {
            Log.Information("Entering UpdateAttendenceAsync for AttendenceSource: {AttendenceSource}", attendence);

            var existingData = await _context.AttendenceSources
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.SourceID == attendence.SourceID);

            if (existingData == null)
            {
                Log.Warning("No existing AttendenceSource found for ID: {SourceID}", attendence.SourceID);
                return;
            }

            var options = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };

            var beforeData = System.Text.Json.JsonSerializer.Serialize(existingData, options);

            _context.Entry(attendence).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            var afterData = System.Text.Json.JsonSerializer.Serialize(attendence, options);

            var audit = new Audit_AttendenceSource
            {
                Audit_Attendenceid = Guid.NewGuid(),
                SourceID = attendence.SourceID,
                Name = attendence.Name,
                Type = attendence.Type,
                Location = attendence.Location,
                Status = attendence.Status,
                CompanyBranchId = attendence.CompanyBranchId,
                ActionType = "UPDATE",
                BeforeData = beforeData,
                AfterData = afterData,
                ChangedBy = Environment.UserName,  
                ChangedDate = DateTime.Now
            };

            await _context.Audit_AttendenceSources.AddAsync(audit);
            await _context.SaveChangesAsync();

            Log.Information("Exiting UpdateAttendenceAsync successfully for AttendenceSource: {AttendenceSource}", attendence);
        }



        public async Task<List<Audit_AttendenceSource>> GetAudit_AttendenceSourcesAsync()
        {
            return await _context.Audit_AttendenceSources
                .AsNoTracking()
                .ToListAsync();
        }



        public async Task<Audit_AttendenceSource?> GetAudit_AttendenceSourceByIdAsync(Guid SourceID)
        {
            return await _context.Audit_AttendenceSources
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.SourceID == SourceID);
        }





        // EmployeeAttendanceSource
        public async Task<List<EmployeeAttendanceSource>> GetAllEmployeeAttendanceSourcesAsync()
        {
            return await _context.EmployeeAttendanceSources
                .AsNoTracking()
                .OrderByDescending(e => e.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<EmployeeAttendanceSource>> GetEmployeeAttendanceSourcesByEmployeeIdAsync(Guid employeeId)
        {
            return await _context.EmployeeAttendanceSources
                .AsNoTracking()
                .Where(e => e.EmployeeId == employeeId)
                .OrderByDescending(e => e.CreatedDate)
                .ToListAsync();
        }

        public async Task<EmployeeAttendanceSource> GetEmployeeAttendanceSourceByEmployeeIdAndSourceIdAsync(Guid employeeId, Guid sourceId)
        {
            return await _context.EmployeeAttendanceSources
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId && e.SourceID == sourceId);
        }

        public async Task<EmployeeAttendanceSource> CreateOrUpdateEmployeeAttendanceSourceAsync(EmployeeAttendanceSource employeeAttendanceSource)
        {
            var existing = await _context.EmployeeAttendanceSources
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeAttendanceSource.EmployeeId && e.SourceID == employeeAttendanceSource.SourceID);

            if (existing != null)
            {
                // Update existing record
                existing.BiometricCode = employeeAttendanceSource.BiometricCode;
                existing.ModifiedDate = DateTime.UtcNow;
                existing.ModifiedBy = employeeAttendanceSource.ModifiedBy;
                _context.EmployeeAttendanceSources.Update(existing);
                await _context.SaveChangesAsync();
                return existing;
            }
            else
            {
                // Create new record
                employeeAttendanceSource.EmployeeAttendanceSouceId = Guid.NewGuid();
                employeeAttendanceSource.CreatedDate = DateTime.UtcNow;
                employeeAttendanceSource.ModifiedDate = DateTime.UtcNow;
                await _context.EmployeeAttendanceSources.AddAsync(employeeAttendanceSource);
                await _context.SaveChangesAsync();
                return employeeAttendanceSource;
            }
        }

        //EmployeeMovement DAL Code ---------

        public async Task<bool> IsOvertimeAllowedAsync(Guid employeeId)
        {
            var setup = await _context.EmployeeAttendanceSetups
                .FirstOrDefaultAsync(x => x.EmployeeID == employeeId);

            return setup != null && setup.OvertimeAllowed;
        }



        public async Task<EmployeeAttendanceSource?> GetAttendanceSourceAsync(Guid employeeId, Guid sourceId)
        {
            return await _context.EmployeeAttendanceSources
                .FirstOrDefaultAsync(x => x.EmployeeId == employeeId && x.SourceID == sourceId);
        }

        public async Task InsertMovementAsync(EmployeeMovement movement)
        {
            await _context.EmployeeMovements.AddAsync(movement);
        }

        







        public async Task CreateMovementAsync(EmployeeMovement movement)
        {
            await _context.EmployeeMovements.AddAsync(movement);
            await _context.SaveChangesAsync();
        }


        public async Task<List<EmployeeMovement>> GetOldEmployeeMovementAsync(DateTime cutoffDate)
        {
            return await _context.EmployeeMovements
                .Where(e => e.CreatedDate < cutoffDate)
                .ToListAsync();
        }


        public async Task AddHistoryRecordsAsync(List<Hist_Employeemovement> historyData)
        {
            await _context.Hist_Employeemovements.AddRangeAsync(historyData);
        }

        public void RemoveOldmovement(List<EmployeeMovement> oldContacts)
        {
            _context.EmployeeMovements.RemoveRange(oldContacts);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }






        public async Task<OvertimeDailyDetail?> UpsertOvertimeAfterCheckoutAsync(Guid employeeId, Guid shiftId, Guid branchOtSettingId, DateTime checkoutTime)
        {
            // Get all movements for that employee & shift on the same day
            var date = checkoutTime.Date;

            var fromUnix = new DateTimeOffset(date).ToUnixTimeSeconds();
            var toUnix = new DateTimeOffset(date.AddDays(1).AddTicks(-1)).ToUnixTimeSeconds();

            var movements = await _context.EmployeeMovements
                .Where(m => m.EmployeeAttendanceSource.EmployeeId == employeeId &&
                            //m.ShiftID == shiftId &&
                             m.MovementTimeUnix >= fromUnix &&
                    m.MovementTimeUnix <= toUnix)
                .ToListAsync();

            if (!movements.Any()) return null;

            // Pick first CheckIn and last CheckOut
            var firstCheckIn = movements
                .Where(m => m.MovementType == "In")
                .OrderBy(m => m.MovementTimeUnix)
                .FirstOrDefault();

            var lastCheckOut = movements
                .Where(m => m.MovementType == "Out")
                .OrderByDescending(m => m.MovementTimeUnix)
                .FirstOrDefault();

            if (firstCheckIn == null || lastCheckOut == null)
                return null;

            // Worked duration
            //var workedDuration = lastCheckOut.MovementTime - firstCheckIn.MovementTime;
            var workedDuration = DateTimeOffset.FromUnixTimeSeconds(lastCheckOut.MovementTimeUnix).UtcDateTime
                        - DateTimeOffset.FromUnixTimeSeconds(firstCheckIn.MovementTimeUnix).UtcDateTime;

            // Shift duration
            var shift = await _context.Shifts.FirstOrDefaultAsync(s => s.ShiftID == shiftId);
            if (shift == null) return null;

            //var shiftDuration = shift.EndTime - shift.StartTime;
            var shiftDuration = shift.EndTime > shift.StartTime
               ? shift.EndTime - shift.StartTime
            : (new TimeSpan(24, 0, 0) - shift.StartTime) + shift.EndTime; // handle overnight shifts

            // If worked ≤ shift → no overtime
            if (workedDuration <= shiftDuration) return null;

            var overtime = workedDuration - shiftDuration;

            string overtimeType;
            var dayOfWeek = checkoutTime.DayOfWeek; // Sunday=0, Monday=1, ...

            // Static weekend assumption: Saturday & Sunday
            if (dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday)
            {
                overtimeType = "Weekend";
            }
            else
            {
                overtimeType = "Weekday";
            }

            // Check existing OT record
            var existingOt = await _context.OvertimeDailyDetails
                .FirstOrDefaultAsync(o => o.EmployeeID == employeeId
                                          && o.BranchOTSettingID == branchOtSettingId
                                          && o.OverTimeDate == date
                                          && o.CheckinMovementID == firstCheckIn.MovementID);

            if (existingOt != null)
            {
                existingOt.CalculatedOT = (decimal)overtime.TotalHours;
                existingOt.OverTimeType = overtimeType;
                _context.OvertimeDailyDetails.Update(existingOt);
            }
            else
            {
                var newOt = new OvertimeDailyDetail
                {
                    OvertimeDailyDetailID = Guid.NewGuid(),
                    EmployeeID = employeeId,
                    BranchOTSettingID = branchOtSettingId,
                    CheckinMovementID = firstCheckIn.MovementID,
                    CheckOutMovementID = lastCheckOut.MovementID,
                    CalculatedOT = (decimal)overtime.TotalHours,
                    RequestStatus = "Pending",
                    OverTimeDate = date,
                    OverTimeType = overtimeType


                };
                await _context.OvertimeDailyDetails.AddAsync(newOt);
                existingOt = newOt;
            }

            await _context.SaveChangesAsync();
            return existingOt;
        }



        public async Task<List<EmployeeMovement>> GetMovementsByEmployeeIdAsync(Guid employeeId)
        {
            return await _context.EmployeeMovements
                .AsNoTracking()
                .AsSplitQuery()
                .Where(em => em.EmployeeAttendanceSource.EmployeeId == employeeId)
                .Include(em => em.EmployeeAttendanceSource)
                    .ThenInclude(eas => eas.EmployeeBasicDetail)
                .OrderByDescending(em => em.MovementTimeUnix)
                .ToListAsync();
        }

        public async Task<List<EmployeeMovement>> GetAllMovementsAsync(Guid? companyBranchId = null)
        {
            var query = _context.EmployeeMovements
                .AsNoTracking()
                .AsSplitQuery()
                .Include(em => em.EmployeeAttendanceSource)
                    .ThenInclude(eas => eas.EmployeeBasicDetail)
                .Include(em => em.EmployeeAttendanceSource)
                    .ThenInclude(eas => eas.AttendenceSource)
                .AsQueryable();

            if (companyBranchId.HasValue)
            {
                query = query.Where(em => em.EmployeeAttendanceSource.EmployeeBasicDetail.CompanyBranchId == companyBranchId.Value);
            }

            return await query
                .OrderByDescending(em => em.MovementTimeUnix)
                .ToListAsync();
        }


        public async Task<List<EmployeeMovement>> GetAllMovementsAsyncc()
        {
            return await _context.EmployeeMovements
                .AsNoTracking()
                .AsSplitQuery()
                .Include(em => em.EmployeeAttendanceSource)
                    .ThenInclude(eas => eas.EmployeeBasicDetail)
                .OrderByDescending(em => em.MovementTimeUnix)
                .ToListAsync();
        }

        /// <summary>
        /// Data Layer: Gets the latest check-in movement time for an employee on a specific date
        /// This method queries the EmployeeMovements table for the specified date and returns the latest "In" movement
        /// </summary>
        /// <param name="employeeId">Employee ID to filter movements</param>
        /// <param name="date">Date to get movements for (only date part is used, time is ignored)</param>
        /// <returns>Latest check-in movement for the specified date, or null if not found</returns>
        public async Task<EmployeeMovement?> GetLatestCheckInByDateAsync(Guid employeeId, DateTime date)
        {
            // Get the specified date range in Unix timestamp (using UTC)
            var targetDate = date.Date.ToUniversalTime();
            var startOfDay = new DateTimeOffset(targetDate).ToUnixTimeSeconds();
            var endOfDay = new DateTimeOffset(targetDate.AddDays(1).AddSeconds(-1)).ToUnixTimeSeconds();

            // Query for the latest check-in movement (MovementType = "In") on the specified date
            var latestCheckIn = await _context.EmployeeMovements
                .Include(em => em.EmployeeAttendanceSource)
                .Where(em => em.EmployeeAttendanceSource.EmployeeId == employeeId
                    && em.MovementTimeUnix >= startOfDay
                    && em.MovementTimeUnix <= endOfDay
                    && (em.MovementType.ToLower() == "in" || em.MovementType.ToLower() == "check-in"))
                .OrderByDescending(em => em.MovementTimeUnix)
                .FirstOrDefaultAsync();

            return latestCheckIn;
        }

        /// <summary>
        /// Data Layer: Gets the latest check-out movement time for an employee on a specific date
        /// This method queries the EmployeeMovements table for the specified date and returns the latest "Out" movement
        /// </summary>
        /// <param name="employeeId">Employee ID to filter movements</param>
        /// <param name="date">Date to get movements for (only date part is used, time is ignored)</param>
        /// <returns>Latest check-out movement for the specified date, or null if not found</returns>
        public async Task<EmployeeMovement?> GetLatestCheckOutByDateAsync(Guid employeeId, DateTime date)
        {
            // Get the specified date range in Unix timestamp (using UTC)
            var targetDate = date.Date.ToUniversalTime();
            var startOfDay = new DateTimeOffset(targetDate).ToUnixTimeSeconds();
            var endOfDay = new DateTimeOffset(targetDate.AddDays(1).AddSeconds(-1)).ToUnixTimeSeconds();

            // Query for the latest check-out movement (MovementType = "Out") on the specified date
            var latestCheckOut = await _context.EmployeeMovements
                .Include(em => em.EmployeeAttendanceSource)
                .Where(em => em.EmployeeAttendanceSource.EmployeeId == employeeId
                    && em.MovementTimeUnix >= startOfDay
                    && em.MovementTimeUnix <= endOfDay
                    && (em.MovementType.ToLower() == "out" || em.MovementType.ToLower() == "check-out"))
                .OrderByDescending(em => em.MovementTimeUnix)
                .FirstOrDefaultAsync();

            return latestCheckOut;
        }

        //Employee movement Register
        public async Task<List<Guid>> GetManagedEmployeeIdsAsync(Guid managerId)
        {
            var directReports = await _context.EmployeeBasicDetails
                .Where(e => e.ManagerId == managerId)
                .Select(e => e.EmployeeId)
                .ToListAsync();

            var allEmployeeIds = new List<Guid> { managerId };

            foreach (var empId in directReports)
            {
                allEmployeeIds.Add(empId);
                var subReports = await GetManagedEmployeeIdsAsync(empId);
                allEmployeeIds.AddRange(subReports);
            }

            return allEmployeeIds.Distinct().ToList();
        }


        public async Task<List<EmployeeMovement>> EmployeeMovementsByDateRangeAsync(List<Guid> employeeIds, DateTime startDate, DateTime endDate)
        {
            // Get timezone from first employee's company, fallback to IST if not found
            TimeZoneInfo companyTimeZone;
            if (employeeIds != null && employeeIds.Any())
            {
                var firstEmployee = await _context.EmployeeBasicDetails
                    .Include(e => e.Company)
                    .FirstOrDefaultAsync(e => employeeIds.Contains(e.EmployeeId));
                
                if (firstEmployee?.Company != null && !string.IsNullOrWhiteSpace(firstEmployee.Company.Timezone))
                {
                    try
                    {
                        companyTimeZone = TimeZoneInfo.FindSystemTimeZoneById(firstEmployee.Company.Timezone);
                    }
                    catch
                    {
                        // Fallback to IST if timezone is invalid
                        companyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                    }
                }
                else
                {
                    companyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                }
            }
            else
            {
                companyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            }
            
            // Convert startDate to company timezone: 2025-12-06 00:00:00 (start of day to capture all records)
            var startDateLocal = new DateTime(startDate.Year, startDate.Month, startDate.Day, 0, 0, 0, DateTimeKind.Unspecified);
            var startDateUTC = TimeZoneInfo.ConvertTimeToUtc(startDateLocal, companyTimeZone);
            var startTimestamp = new DateTimeOffset(startDateUTC).ToUnixTimeSeconds();
            
            // Convert endDate to company timezone: 2025-12-06 23:59:59 (inclusive)
            // Use 23:59:59.999 to ensure we capture all records up to the last millisecond of the day
            var endDateLocal = new DateTime(endDate.Year, endDate.Month, endDate.Day, 23, 59, 59, 999, DateTimeKind.Unspecified);
            var endDateUTC = TimeZoneInfo.ConvertTimeToUtc(endDateLocal, companyTimeZone);
            var endTimestamp = new DateTimeOffset(endDateUTC).ToUnixTimeSeconds();

            return await _context.EmployeeMovements
                .Include(em => em.EmployeeAttendanceSource).ThenInclude(eas => eas.EmployeeBasicDetail)
                    .ThenInclude(ebd => ebd.Company)
                .Include(em => em.EmployeeAttendanceSource).ThenInclude(eas => eas.AttendenceSource)
                .Where(em => employeeIds.Contains(em.EmployeeAttendanceSource.EmployeeId)
                    && em.MovementTimeUnix >= startTimestamp
                    && em.MovementTimeUnix <= endTimestamp)
                .OrderBy(em => em.MovementTimeUnix)
                .ToListAsync();
        }


        public async Task<List<EmployeeMovement>> GetEmployeeMovementsByEmployeeIdAsync(Guid employeeId, DateTime startDate, DateTime endDate)
        {
            // Get timezone from employee's company, fallback to IST if not found
            TimeZoneInfo companyTimeZone;
            var employee = await _context.EmployeeBasicDetails
                .Include(e => e.Company)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
            
            if (employee?.Company != null && !string.IsNullOrWhiteSpace(employee.Company.Timezone))
            {
                try
                {
                    companyTimeZone = TimeZoneInfo.FindSystemTimeZoneById(employee.Company.Timezone);
                }
                catch
                {
                    // Fallback to IST if timezone is invalid
                    companyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                }
            }
            else
            {
                companyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            }

            // Convert startDate to company timezone: 2025-12-06 00:00:00 (start of day to capture all records)
            var startDateLocal = new DateTime(startDate.Year, startDate.Month, startDate.Day, 0, 0, 0, DateTimeKind.Unspecified);
            var startDateUTC = TimeZoneInfo.ConvertTimeToUtc(startDateLocal, companyTimeZone);
            var startTimestamp = new DateTimeOffset(startDateUTC).ToUnixTimeSeconds();
            
            // Convert endDate to company timezone: 2025-12-06 23:59:59 (inclusive)
            var endDateLocal = new DateTime(endDate.Year, endDate.Month, endDate.Day, 23, 59, 59, 999, DateTimeKind.Unspecified);
            var endDateUTC = TimeZoneInfo.ConvertTimeToUtc(endDateLocal, companyTimeZone);
            var endTimestamp = new DateTimeOffset(endDateUTC).ToUnixTimeSeconds();

            return await _context.EmployeeMovements
                .Include(em => em.EmployeeAttendanceSource).ThenInclude(eas => eas.EmployeeBasicDetail)
                    .ThenInclude(ebd => ebd.Company)
                .Include(em => em.EmployeeAttendanceSource).ThenInclude(eas => eas.AttendenceSource)
                .Where(em => em.EmployeeAttendanceSource.EmployeeId == employeeId
                    && em.MovementTimeUnix >= startTimestamp
                    && em.MovementTimeUnix <= endTimestamp)
                .ToListAsync();
        }






        //Attendencepolicy

        public async Task<AttendencePolicy> CreatePolicyAsync(AttendencePolicy policy)
        {
            _context.AttendencePolicies.Add(policy);
            await _context.SaveChangesAsync();
            return policy;
        }

        public async Task<List<AttendencePolicy>> GetAllPoliciesAsync()
        {
            return await _context.AttendencePolicies
                .AsNoTracking()
                .OrderBy(p => p.PolicyId)
                .ToListAsync();
        }

        public async Task<AttendencePolicy?> GetPolicyByIdAsync(Guid id)
        {
            return await _context.AttendencePolicies.FindAsync(id);
        }

        public async Task<AttendencePolicy?> UpdatePolicyAsync(AttendencePolicy policy)
        {
            var existing = await _context.AttendencePolicies.FindAsync(policy.PolicyId);
            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(policy);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task DeactivateAllPoliciesAsync()
        {
            var activePolicies = await _context.AttendencePolicies
                .Where(p => p.Status == 1)
                .ToListAsync();

            foreach (var policy in activePolicies)
            {
                policy.Status = 0;
            }

            await _context.SaveChangesAsync();
        }
        public async Task<EmployeeAttendencepolicy> GetPolicy(Guid employeeId, int month, int year)
        {
            var policy = await _context.EmployeeAttendencepolicies
                .FirstOrDefaultAsync(p => p.EmployeeId == employeeId && p.Month == month && p.Year == year);

            if (policy == null)
                throw new Exception("Attendance policy not found for the specified employee and month.");

            return policy;
        }





        //public async Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(List<Guid> shiftIds, DateTime date)
        //{
        //    var policy = await _context.AttendencePolicies.FirstOrDefaultAsync();
        //    if (policy == null)
        //        throw new Exception("Attendance policy not configured!");

        //    // ---- Date window ----
        //    var startOfDay = new DateTimeOffset(date.Date).ToUnixTimeSeconds();
        //    var endOfDay = new DateTimeOffset(date.Date.AddDays(1).AddTicks(-1)).ToUnixTimeSeconds();

        //    // ---- Shift allocated employees ----
        //    var shiftAllocations = await _context.ShiftAllocations
        //        .Include(sa => sa.Shift)
        //        .Include(sa => sa.EmployeeBasicDetail)
        //        .Where(sa => sa.ShiftID.HasValue && shiftIds.Contains(sa.ShiftID.Value) && sa.EffectiveDate <= date)
        //        .GroupBy(sa => sa.EmployeeId)
        //        .Select(g => g.OrderByDescending(x => x.EffectiveDate).FirstOrDefault())
        //        .ToListAsync();

        //    if (!shiftAllocations.Any())
        //        return new List<EmployeeAttendanceDailyDetail>();

        //    var employeeIds = shiftAllocations.Select(sa => sa.EmployeeId.Value).ToList();

        //    // ---- Movements (With Attendance Source) ----
        //    var movements = await (
        //        from m in _context.EmployeeMovements
        //        join e in _context.EmployeeAttendanceSources
        //            on m.EmployeeAttendanceSouceId equals e.EmployeeAttendanceSouceId
        //        where employeeIds.Contains(e.EmployeeId)
        //            && m.MovementTimeUnix >= startOfDay
        //            && m.MovementTimeUnix <= endOfDay
        //        select new EmployeeMovement
        //        {
        //            MovementID = m.MovementID,
        //            MovementType = m.MovementType,
        //            MovementTimeUnix = m.MovementTimeUnix,
        //            EmployeeAttendanceSouceId = m.EmployeeAttendanceSouceId,
        //            EmployeeAttendanceSource = e
        //        }
        //    ).ToListAsync();

        //    // ---- Leaves ----
        //    var leaves = await _context.LeaveApplys
        //        .Include(l => l.LeaveTypeMaster)
        //        .Where(l => employeeIds.Contains(l.EmployeeId) &&
        //                    l.RequestStatus == "Approved" &&
        //                    l.Startdate.Date <= date.Date &&
        //                    l.Enddate.Date >= date.Date)
        //        .ToListAsync();

        //    // ---- Holidays ----
        //    var holidays = await _context.HolidayMasters
        //        .Where(h => h.Date == startOfDay)
        //        .ToListAsync();

        //    // ---- Weekly Offs (Fixed SQL -> Memory Translation) ----
        //    var weeklyOffs = (await _context.ShiftWeeklyoffs
        //        .Where(w => shiftIds.Contains(w.ShiftID))
        //        .ToListAsync())
        //        .GroupBy(w => w.ShiftID)
        //        .ToDictionary(g => g.Key, g => g.Select(x => x.WeeklyOffDay).ToList());

        //    var results = new List<EmployeeAttendanceDailyDetail>();

        //    foreach (var allocation in shiftAllocations)
        //    {
        //        var emp = allocation.EmployeeBasicDetail;
        //        var shift = allocation.Shift;

        //        // ---- Movements for employee ----
        //        var empMovements = movements
        //            .Where(m => m.EmployeeAttendanceSource.EmployeeId == emp.EmployeeId)
        //            .OrderBy(m => m.MovementTimeUnix)
        //            .ToList();

        //        var firstIn = empMovements.FirstOrDefault(m => m.MovementType.Equals("In", StringComparison.OrdinalIgnoreCase));
        //        var lastOut = empMovements.LastOrDefault(m => m.MovementType.Equals("Out", StringComparison.OrdinalIgnoreCase));

        //        long inUnix = firstIn?.MovementTimeUnix ?? 0;
        //        long outUnix = lastOut?.MovementTimeUnix ?? 0;

        //        var record = await _context.employeeAttendanceDailyDetails
        //            .FirstOrDefaultAsync(a => a.EmployeeId == emp.EmployeeId && a.AttendanceDate == date.Date)
        //            ?? new EmployeeAttendanceDailyDetail
        //            {
        //                EmployeeAttendanceDailyDetailId = Guid.NewGuid(),
        //                EmployeeId = emp.EmployeeId,
        //                ShiftID = shift.ShiftID,
        //                AttendanceDate = date.Date
        //            };

        //        record.InTime = inUnix;
        //        record.OutTime = outUnix;

        //        // ---- Day Type Status Logic ----
        //        var dayOfWeek = date.DayOfWeek.ToString();

        //        if (holidays.Any())
        //        {
        //            record.DayType = "Holiday";
        //            record.DayStatus = "Holiday";
        //        }
        //        else if (weeklyOffs.ContainsKey(shift.ShiftID) && weeklyOffs[shift.ShiftID].Contains(dayOfWeek))
        //        {
        //            record.DayType = "Weekend";
        //            record.DayStatus = "Weekend Off";
        //        }
        //        else
        //        {
        //            record.DayType = "Weekday";
        //        }

        //        // ---- Attendance decision ----
        //        var leave = leaves.FirstOrDefault(l => l.EmployeeId == emp.EmployeeId);

        //        if (leave != null)
        //        {
        //            record.DayStatus = "Leave";
        //        }
        //        else if (empMovements.Any())
        //        {
        //            record.DayStatus = "Present";

        //            var inTime = inUnix > 0 ? DateTimeOffset.FromUnixTimeSeconds(inUnix).UtcDateTime : (DateTime?)null;
        //            var outTime = outUnix > 0 ? DateTimeOffset.FromUnixTimeSeconds(outUnix).UtcDateTime : (DateTime?)null;

        //            if (inTime.HasValue)
        //            {
        //                var shiftStart = date.Date + shift.StartTime;
        //                record.LateIn = inTime > shiftStart.Add(shift.StartTimeGracePeriod) ? 1 : 0;
        //            }

        //            if (outTime.HasValue)
        //            {
        //                var shiftEnd = date.Date + shift.EndTime;
        //                record.EarlyOut = outTime < shiftEnd.Subtract(shift.EndTimeGracePeriod) ? 1 : 0;
        //            }

        //            if (inTime.HasValue && outTime.HasValue)
        //            {
        //                var totalHours = (outTime.Value - inTime.Value).TotalHours;
        //                record.TotalHours = (decimal)totalHours;
        //                record.HalfDays = record.TotalHours < (decimal)shift.HalfDayDuration.TotalHours ? 1 : 0;
        //            }
        //        }
        //        else
        //        {
        //            record.DayStatus = "Uninformed Leave";
        //        }

        //        // ---- Save or Update ----
        //        if (_context.Entry(record).State == EntityState.Detached)
        //            _context.employeeAttendanceDailyDetails.Add(record);
        //        else
        //            _context.employeeAttendanceDailyDetails.Update(record);

        //        results.Add(record);
        //    }

        //    await _context.SaveChangesAsync();
        //    return results;
        //}


        //public async Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(Guid shiftId, DateTime date)
        //{
        //    var policy = await _context.AttendencePolicies.FirstOrDefaultAsync();
        //    if (policy == null)
        //        throw new Exception("Attendance policy not configured!");
        //    var fromDate = date.Date; // 00:00 today
        //    var toDate = fromDate.AddDays(1).AddSeconds(-1); // 23:59:59 today
        //                                                     //long startOfDay = new DateTimeOffset(date.Date).ToUnixTimeSeconds();
        //                                                     //long endOfDay = new DateTimeOffset(date.Date.AddDays(1).AddTicks(-1)).ToUnixTimeSeconds();
        //    var startOfDay = new DateTimeOffset(fromDate).ToUnixTimeSeconds();
        //    var endOfDay = new DateTimeOffset(toDate).ToUnixTimeSeconds();
        //    // Get employees allocated to the shift
        //    var shiftAllocations = await _context.ShiftAllocations
        //        .Include(sa => sa.Shift)
        //        .Include(sa => sa.EmployeeBasicDetail)
        //        .Where(sa => sa.ShiftID == shiftId && sa.EffectiveDate <= date)
        //        .GroupBy(sa => sa.EmployeeId)
        //        .Select(g => g.OrderByDescending(x => x.EffectiveDate).FirstOrDefault())
        //        .ToListAsync();
        //    if (!shiftAllocations.Any())
        //        return new List<EmployeeAttendanceDailyDetail>();
        //    var employeeIds = shiftAllocations.Select(sa => sa.EmployeeId.Value).ToList();
        //    // Fetch movement, leave, holiday, and weekly off data

        //    var movements = await (
        //       from m in _context.EmployeeMovements
        //       join e in _context.EmployeeAttendanceSources
        //           on m.EmployeeAttendanceSouceId equals e.EmployeeAttendanceSouceId
        //       where employeeIds.Contains(e.EmployeeId)
        //           && m.MovementTimeUnix >= startOfDay
        //           && m.MovementTimeUnix <= endOfDay
        //       select new EmployeeMovement
        //       {
        //           MovementID = m.MovementID,
        //           MovementType = m.MovementType,
        //           MovementTimeUnix = m.MovementTimeUnix,
        //           EmployeeAttendanceSouceId = m.EmployeeAttendanceSouceId,
        //           EmployeeAttendanceSource = m.EmployeeAttendanceSource,
        //           //EmployeeAttendanceSource = e
        //       }
        //   ).ToListAsync();


        //    List<LeaveApply> leaves = new();
        //    try
        //    {
        //        leaves = await _context.LeaveApplys
        //            .Include(l => l.LeaveTypeMaster)
        //            .Where(l => employeeIds.Contains(l.EmployeeId) &&
        //                        l.RequestStatus == "Approved" &&
        //                        l.Startdate.Date <= date.Date &&
        //                        l.Enddate.Date >= date.Date)
        //            .ToListAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the error but don't stop execution
        //        Console.WriteLine($"Leave query failed: {ex.Message}");
        //        leaves = new List<LeaveApply>(); // continue with empty list
        //    }

        //    var holidays = await _context.HolidayMasters
        //        .Where(h => h.Date == startOfDay)
        //        .ToListAsync();
        //    var weeklyOffDays = await _context.ShiftWeeklyoffs
        //        .Where(w => w.ShiftID == shiftId)
        //        .Select(w => w.WeeklyOffDay)
        //        .ToListAsync();
        //    var results = new List<EmployeeAttendanceDailyDetail>();
        //    foreach (var allocation in shiftAllocations)
        //    {
        //        var emp = allocation.EmployeeBasicDetail;
        //        var shift = allocation.Shift;
        //        var empMovements = movements.Where(m => m.EmployeeAttendanceSource.EmployeeId == emp.EmployeeId).ToList();
        //        var firstIn = empMovements
        //            .Where(m => m.MovementType == "In" || m.MovementType == "IN")
        //            .OrderBy(m => m.MovementTimeUnix)
        //            .FirstOrDefault();
        //        var lastOut = empMovements
        //            .Where(m => m.MovementType == "Out" || m.MovementType == "OUT")
        //            .OrderByDescending(m => m.MovementTimeUnix)
        //            .FirstOrDefault();
        //        long inUnix = firstIn?.MovementTimeUnix ?? 0;
        //        long outUnix = lastOut?.MovementTimeUnix ?? 0;

        //        // Check existing record
        //        var existingRecord = await _context.employeeAttendanceDailyDetails
        //            .FirstOrDefaultAsync(a => a.EmployeeId == emp.EmployeeId && a.AttendanceDate == date.Date);
        //        var record = existingRecord ?? new EmployeeAttendanceDailyDetail
        //        {
        //            EmployeeAttendanceDailyDetailId = Guid.NewGuid(),
        //            EmployeeId = emp.EmployeeId,
        //            ShiftID = shift.ShiftID,
        //            AttendanceDate = date.Date
        //        };
        //        record.InTime = inUnix;
        //        record.OutTime = outUnix;
        //        // Determine day type (Holiday, Weekend, or Weekday)
        //        var dayOfWeek = date.DayOfWeek.ToString();
        //        if (holidays.Any(h => h.Date == startOfDay))
        //        {
        //            record.DayType = "Holiday";
        //            record.DayStatus = "Holiday";
        //        }
        //        else if (weeklyOffDays.Contains(dayOfWeek))
        //        {
        //            record.DayType = "Weekend";
        //            record.DayStatus = "Weekend Off";
        //        }
        //        else
        //        {
        //            record.DayType = "Weekday";
        //        }
        //        DateTime? inTime = firstIn != null ? DateTimeOffset.FromUnixTimeSeconds(inUnix).UtcDateTime : null;
        //        DateTime? outTime = lastOut != null ? DateTimeOffset.FromUnixTimeSeconds(outUnix).UtcDateTime : null;
        //        // Leave Check
        //        var leave = leaves.FirstOrDefault(l => l.EmployeeId == emp.EmployeeId);
        //        if (leave != null)
        //        {
        //            record.DayStatus = "Leave";
        //        }
        //        else if (empMovements.Any())
        //        {
        //            record.DayStatus = "Present";
        //            // LateIn check
        //            if (inTime.HasValue)
        //            {
        //                var shiftStart = date.Date + shift.StartTime;
        //                if (inTime.Value > shiftStart.Add(shift.StartTimeGracePeriod))
        //                {
        //                    record.LateIn = 1;
        //                    if (policy.LateInToHalfDay > 0 && record.LateIn >= policy.LateInToHalfDay)
        //                        record.HalfDays = 1;
        //                }
        //                else
        //                {
        //                    record.LateIn = 0;
        //                }
        //            }
        //            // EarlyOut check
        //            if (outTime.HasValue)
        //            {
        //                var shiftEnd = date.Date + shift.EndTime;
        //                if (outTime.Value < shiftEnd.Subtract(shift.EndTimeGracePeriod))
        //                {
        //                    record.EarlyOut = 1;
        //                }
        //                else
        //                {
        //                    record.EarlyOut = 0;
        //                }
        //            }
        //            // Total hours calculation
        //            if (inTime.HasValue && outTime.HasValue)
        //            {
        //                var totalDuration = (outTime.Value - inTime.Value).TotalHours;
        //                record.TotalHours = (decimal)totalDuration;
        //                if (record.TotalHours < (decimal)shift.HalfDayDuration.TotalHours)
        //                    record.HalfDays = 1;
        //            }
        //        }
        //        else
        //        {
        //            // No movement → Uninformed Leave
        //            record.DayStatus = "Uninformed Leave";
        //            record.TotalHours = 0;
        //        }
        //        // Save/update logic
        //        if (existingRecord == null)
        //            _context.employeeAttendanceDailyDetails.Add(record);
        //        else
        //            _context.employeeAttendanceDailyDetails.Update(record);
        //        results.Add(record);
        //    }
        //    await _context.SaveChangesAsync();
        //    return results;
        //}


        public async Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(Guid shiftId, DateTime date)
        {
            try
            {
                // ---------------- CONFIGURATION FETCH ----------------
                var policy = await _context.AttendencePolicies.FirstOrDefaultAsync();
                if (policy == null)
                    throw new Exception("Attendance policy not configured!");

                // ---------------- SHIFT EMPLOYEE MAPPING ----------------
                // First filter by ShiftID and date, then group
                // Filter for non-null ShiftID and EmployeeId at the database level
                var shiftAllocations = await _context.ShiftAllocations
                    .Include(sa => sa.Shift)
                    .Include(sa => sa.EmployeeBasicDetail)
                        .ThenInclude(e => e.Company)
                    .Where(sa => sa.ShiftID.HasValue && 
                                 sa.ShiftID.Value == shiftId && 
                                 sa.EffectiveDate <= date &&
                                 sa.EmployeeId.HasValue)
                    .ToListAsync();

                if (!shiftAllocations.Any())
                    return new List<EmployeeAttendanceDailyDetail>();

                // Group by EmployeeId and get the most recent allocation for each employee
                // Filter out any null or invalid allocations first
                var validAllocations = shiftAllocations
                    .Where(sa => sa != null && 
                                 sa.EmployeeId.HasValue && 
                                 sa.ShiftID.HasValue &&
                                 sa.Shift != null && 
                                 sa.EmployeeBasicDetail != null)
                    .ToList();

                if (!validAllocations.Any())
                    return new List<EmployeeAttendanceDailyDetail>();

                // Group by EmployeeId - extract non-nullable EmployeeId first to avoid nullable issues
                // Use a dictionary approach to be absolutely safe
                var allocationDict = new Dictionary<Guid, ShiftAllocation>();
                foreach (var sa in validAllocations)
                {
                    if (sa.EmployeeId.HasValue)
                    {
                        var empId = sa.EmployeeId.Value;
                        if (!allocationDict.ContainsKey(empId) || 
                            sa.EffectiveDate > allocationDict[empId].EffectiveDate)
                        {
                            allocationDict[empId] = sa;
                        }
                    }
                }
                
                var groupedAllocations = allocationDict.Values
                    .Where(sa => sa != null && 
                                 sa.Shift != null && 
                                 sa.EmployeeBasicDetail != null)
                    .ToList();

                if (!groupedAllocations.Any())
                    return new List<EmployeeAttendanceDailyDetail>();

                var employeeIds = groupedAllocations
                    .Where(sa => sa != null && sa.EmployeeId.HasValue)
                    .Select(sa => sa.EmployeeId.Value) // Safe because we filtered HasValue
                    .Distinct()
                    .ToList();

                if (!employeeIds.Any())
                {
                    return new List<EmployeeAttendanceDailyDetail>();
                }

                // ---------------- PROCESS ATTENDANCE ----------------
                var results = new List<EmployeeAttendanceDailyDetail>();

                foreach (var allocation in groupedAllocations)
                {
                    if (allocation == null)
                        continue;

                    var emp = allocation.EmployeeBasicDetail;
                    var shift = allocation.Shift;

                    // Skip if employee or shift is null, or if shift ID is null
                    if (emp == null || shift == null || !allocation.ShiftID.HasValue)
                    {
                        continue;
                    }

                    // Resolve timezone per employee/company using common utility
                    var companyTimeZone = SD.Nemo.DAL.Utilities.TimezoneHelper.ResolveTimeZone(emp.Company?.Timezone);

                    // Build day window in company local time
                    var localDayStart = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Unspecified);
                    var localDayEnd = localDayStart.AddDays(1).AddTicks(-1);

                    // Use local day for attendance date storage / matching
                    var attendanceDateLocal = localDayStart;

                    // Convert local time to UTC - TimeZoneInfo.ConvertTimeToUtc treats Unspecified as being in the source timezone
                    var startOfDayUtc = TimeZoneInfo.ConvertTimeToUtc(localDayStart, companyTimeZone);
                    var endOfDayUtc = TimeZoneInfo.ConvertTimeToUtc(localDayEnd, companyTimeZone);

                    var startOfDay = new DateTimeOffset(startOfDayUtc, TimeSpan.Zero).ToUnixTimeSeconds();
                    var endOfDay = new DateTimeOffset(endOfDayUtc, TimeSpan.Zero).ToUnixTimeSeconds();

                    // Movements for this employee in the computed window
                    // First, get all source IDs for this employee
                    var employeeId = emp.EmployeeId; // EmployeeId is non-nullable Guid in EmployeeBasicDetail
                    var empSourceIds = await _context.EmployeeAttendanceSources
                        .Where(s => s.EmployeeId == employeeId)
                        .Select(s => s.EmployeeAttendanceSouceId)
                        .ToListAsync();

                    // Query 1: Movements with matching source IDs
                    var movementsBySource = await _context.EmployeeMovements
                    .Where(m => empSourceIds.Contains(m.EmployeeAttendanceSouceId) &&
                                m.MovementTimeUnix >= startOfDay &&
                                m.MovementTimeUnix <= endOfDay)
                    .Select(m => new EmployeeMovement
                    {
                        MovementID = m.MovementID,
                        MovementType = m.MovementType,
                        MovementTimeUnix = m.MovementTimeUnix,
                        EmployeeAttendanceSouceId = m.EmployeeAttendanceSouceId,
                        EmployeeAttendanceSource = m.EmployeeAttendanceSource
                    })
                    .ToListAsync();

                    // Query 2: Movements via join on EmployeeId (fallback)
                    var movementsByJoin = await (
                    from m in _context.EmployeeMovements
                    join s in _context.EmployeeAttendanceSources
                        on m.EmployeeAttendanceSouceId equals s.EmployeeAttendanceSouceId
                    where s.EmployeeId == employeeId &&
                          m.MovementTimeUnix >= startOfDay &&
                          m.MovementTimeUnix <= endOfDay
                    select new EmployeeMovement
                    {
                        MovementID = m.MovementID,
                        MovementType = m.MovementType,
                        MovementTimeUnix = m.MovementTimeUnix,
                        EmployeeAttendanceSouceId = m.EmployeeAttendanceSouceId,
                        EmployeeAttendanceSource = m.EmployeeAttendanceSource
                    }).ToListAsync();

                    // Query 3: Movements via navigation property (final fallback)
                    var movementsByNav = await _context.EmployeeMovements
                    .Where(m => m.EmployeeAttendanceSource != null &&
                                m.EmployeeAttendanceSource.EmployeeId == employeeId &&
                                m.MovementTimeUnix >= startOfDay &&
                                m.MovementTimeUnix <= endOfDay)
                    .Select(m => new EmployeeMovement
                    {
                        MovementID = m.MovementID,
                        MovementType = m.MovementType,
                        MovementTimeUnix = m.MovementTimeUnix,
                        EmployeeAttendanceSouceId = m.EmployeeAttendanceSouceId,
                        EmployeeAttendanceSource = m.EmployeeAttendanceSource
                    })
                    .ToListAsync();

                    // Combine all results and remove duplicates
                    var empMovements = movementsBySource
                        .Concat(movementsByJoin)
                        .Concat(movementsByNav)
                        .GroupBy(m => m.MovementID)
                        .Select(g => g.First())
                        .ToList();

                    // Leaves for this employee on this date
                    List<LeaveApply> leaves = new();
                    try
                    {
                        leaves = await _context.LeaveApplys
                            .Include(l => l.LeaveTypeMaster)
                            .Where(l => l.EmployeeId == employeeId &&
                                        l.RequestStatus == "Approved" &&
                                        l.Startdate.Date <= date.Date &&
                                        l.Enddate.Date >= date.Date)
                            .ToListAsync();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Leave query failed: {ex.Message}");
                        leaves = new List<LeaveApply>();
                    }

                    // Holiday / weekly off - Compare date portion, not exact timestamp
                    // Convert the attendance date to Unix timestamp range for the full day
                    // Use the local date to create start and end of day in the company timezone
                    var holidayDateStartLocal = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Unspecified);
                    var holidayDateEndLocal = holidayDateStartLocal.AddDays(1).AddTicks(-1);
                    
                    // Convert to UTC and then to Unix timestamp
                    var holidayDateStartUtc = TimeZoneInfo.ConvertTimeToUtc(holidayDateStartLocal, companyTimeZone);
                    var holidayDateEndUtc = TimeZoneInfo.ConvertTimeToUtc(holidayDateEndLocal, companyTimeZone);
                    
                    var holidayDateStartUnix = new DateTimeOffset(holidayDateStartUtc, TimeSpan.Zero).ToUnixTimeSeconds();
                    var holidayDateEndUnix = new DateTimeOffset(holidayDateEndUtc, TimeSpan.Zero).ToUnixTimeSeconds();
                    
                    // Get employee's branch ID from shift (shift is already checked for null above)
                    var employeeBranchId = shift?.CompanyBranchId ?? Guid.Empty;
                    
                    var holidays = await _context.HolidayMasters
                        .Where(h => h.CompanyBranchId == employeeBranchId &&
                                    h.Date >= holidayDateStartUnix && 
                                    h.Date <= holidayDateEndUnix &&
                                    h.status == 1)
                        .ToListAsync();

                    var weeklyOffDays = await _context.ShiftWeeklyoffs
                        .Where(w => w.ShiftID == shiftId)
                        .Select(w => w.WeeklyOffDay)
                        .ToListAsync();

                    // Find In and Out movements - ensure they're different
                    var firstIn = empMovements
                        .Where(m => m.MovementType.Equals("In", StringComparison.OrdinalIgnoreCase))
                        .OrderBy(m => m.MovementTimeUnix)
                        .FirstOrDefault();

                    var lastOut = empMovements
                        .Where(m => m.MovementType.Equals("Out", StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(m => m.MovementTimeUnix)
                        .FirstOrDefault();

                    // Fallback: if no explicit In/Out, use earliest/latest but ensure they're different movements
                    if (firstIn == null && empMovements.Any())
                    {
                        // Use earliest movement as In, but only if it's not already used as Out
                        var earliest = empMovements.OrderBy(m => m.MovementTimeUnix).FirstOrDefault();
                        if (earliest != null && (lastOut == null || earliest.MovementID != lastOut.MovementID))
                        {
                            firstIn = earliest;
                        }
                    }

                    if (lastOut == null && empMovements.Any())
                    {
                        // Get the latest movement that's different from firstIn
                        var candidate = empMovements
                            .Where(m => firstIn == null || m.MovementID != firstIn.MovementID)
                            .OrderByDescending(m => m.MovementTimeUnix)
                            .FirstOrDefault();
                        
                        // Only use it if it's different from firstIn and has a later timestamp
                        if (candidate != null && (firstIn == null || candidate.MovementTimeUnix > firstIn.MovementTimeUnix))
                        {
                            lastOut = candidate;
                        }
                    }

                    // CRITICAL: Never use the same movement for both In and Out
                    if (firstIn != null && lastOut != null && firstIn.MovementID == lastOut.MovementID)
                    {
                        // If they're the same, only use it for InTime, clear OutTime
                        lastOut = null;
                    }

                    long inUnix = firstIn?.MovementTimeUnix ?? 0;
                    long outUnix = lastOut?.MovementTimeUnix ?? 0;


                    // ---------------- EXISTING RECORD CHECK ----------------
                    var existingRecord = await _context.employeeAttendanceDailyDetails
                        .FirstOrDefaultAsync(a =>
                            a.EmployeeId == employeeId &&
                            a.AttendanceDate == attendanceDateLocal &&
                            a.ShiftID == shiftId);

                    var record = existingRecord ?? new EmployeeAttendanceDailyDetail
                    {
                        EmployeeAttendanceDailyDetailId = Guid.NewGuid(),
                        EmployeeId = employeeId,
                        ShiftID = shiftId, // Use the parameter directly since we filtered by it
                        AttendanceDate = attendanceDateLocal
                    };


                    // ---------------- POPULATE VALUES ----------------
                    record.InTime = inUnix;
                    record.OutTime = outUnix;

                    var dayOfWeek = date.DayOfWeek.ToString();

                    if (holidays.Any())
                    {
                        // Check if it's an Optional Holiday and employee has check-in/out
                        var optionalHoliday = holidays.FirstOrDefault(h => h.HolidayType == "Optional Holidays");
                        bool hasEmployeeMovement = empMovements.Any() || inUnix > 0 || outUnix > 0;
                        
                        if (optionalHoliday != null && hasEmployeeMovement)
                        {
                            // Optional Holiday with employee attendance - treat as normal weekday
                            record.DayType = "Weekday";
                        }
                        else
                        {
                            // Regular holiday or Optional Holiday without attendance
                            record.DayType = "Holiday";
                            record.DayStatus = "Holiday";
                        }
                    }
                    else if (weeklyOffDays.Contains(dayOfWeek))
                    {
                        record.DayType = "Weekend";
                        record.DayStatus = "Weekend Off";
                    }
                    else
                    {
                        record.DayType = "Weekday";
                    }


                    // Convert Unix timestamps to local time in company timezone using common utility
                    var inTimeLocal = SD.Nemo.DAL.Utilities.TimezoneHelper.ConvertEpochToLocalTime(inUnix, companyTimeZone);
                    var outTimeLocal = SD.Nemo.DAL.Utilities.TimezoneHelper.ConvertEpochToLocalTime(outUnix, companyTimeZone);

                    var leave = leaves.FirstOrDefault(l => l.EmployeeId == employeeId);

                    if (inTimeLocal.HasValue && outTimeLocal.HasValue)
                    {
                        // Calculate total hours in local time
                        var totalDuration = (outTimeLocal.Value - inTimeLocal.Value).TotalHours;
                        record.TotalHours = (decimal)totalDuration;
                    }
                    if (record.DayType == "Weekday") {
                        if (leave != null)
                        {
                            record.DayStatus = "Leave";
                        }
                        else if (empMovements.Any())
                        {
                            // Initialize as Present, will be updated based on LateIn/EarlyOut/HalfDays
                            record.DayStatus = "Present";
                            
                            // Initialize flags
                            record.LateIn = 0;
                            record.EarlyOut = 0;
                            record.HalfDays = 0;

                            // Calculate total hours first (if both in and out times are available)
                            if (inTimeLocal.HasValue && outTimeLocal.HasValue && shift != null)
                            {
                                // Calculate total hours in local time
                                var totalDuration = (outTimeLocal.Value - inTimeLocal.Value).TotalHours;
                                record.TotalHours = (decimal)totalDuration;

                                // Half day is determined ONLY by total hours worked
                                // If total hours worked is less than half day duration (e.g., 4 hours), it's a half day
                                if (record.TotalHours < (decimal)shift.HalfDayDuration.TotalHours)
                                {
                                    record.HalfDays = 1;
                                    record.DayStatus = "Half Day";
                                    // Clear late in and early out flags when marked as half day
                                    record.LateIn = 0;
                                    record.EarlyOut = 0;
                                }
                                else
                                {
                                    // Check for late in and early out
                                    // Shift start time in company local timezone for the attendance date
                                    var shiftStartLocal = attendanceDateLocal.Date + shift.StartTime;
                                    var shiftEndLocal = attendanceDateLocal.Date + shift.EndTime;

                                    // Check late in
                                    if (inTimeLocal.Value > shiftStartLocal.Add(shift.StartTimeGracePeriod))
                                    {
                                        record.LateIn = 1;
                                        record.DayStatus = "latein";
                                    }

                                    // Check early out
                                    if (outTimeLocal.Value < shiftEndLocal.Subtract(shift.EndTimeGracePeriod))
                                    {
                                        record.EarlyOut = 1;
                                        // If already latein, keep it; otherwise set to lateout
                                        if (record.LateIn != 1)
                                        {
                                            record.DayStatus = "lateout";
                                        }
                                    }
                                }
                            }
                            else if (inTimeLocal.HasValue && !outTimeLocal.HasValue)
                            {
                                // Only check-in, no check-out - can only check for late in
                                if (shift != null)
                                {
                                    var shiftStartLocal = attendanceDateLocal.Date + shift.StartTime;
                                    
                                    if (inTimeLocal.Value > shiftStartLocal.Add(shift.StartTimeGracePeriod))
                                    {
                                        record.LateIn = 1;
                                        record.DayStatus = "latein";
                                    }
                                }
                            }
                            else if (!inTimeLocal.HasValue && outTimeLocal.HasValue)
                            {
                                // Only check-out, no check-in - can only check for early out
                                if (shift != null)
                                {
                                    var shiftEndLocal = attendanceDateLocal.Date + shift.EndTime;
                                    
                                    if (outTimeLocal.Value < shiftEndLocal.Subtract(shift.EndTimeGracePeriod))
                                    {
                                        record.EarlyOut = 1;
                                        record.DayStatus = "lateout";
                                    }
                                }
                            }
                            // If no in/out times, status remains "Present"
                        }
                        else
                        {
                            record.DayStatus = "Uninformed Leave";
                            record.TotalHours = 0;
                        }
                    }

                    // ---------------- SAVE ----------------
                    if (existingRecord == null)
                        _context.employeeAttendanceDailyDetails.Add(record);
                    else
                        _context.employeeAttendanceDailyDetails.Update(record);

                    results.Add(record);

                    // ---------------- CALCULATE OVERTIME ----------------
                    // Calculate overtime if employee has both in and out times
                    // Overtime can occur on any day type (weekday, weekend, or holiday)
                    if (firstIn != null && lastOut != null && 
                        inTimeLocal.HasValue && outTimeLocal.HasValue && 
                        shift != null)
                    {
                        try
                        {
                            // Check if overtime is allowed for this employee
                            var isOvertimeAllowed = await IsOvertimeAllowedAsync(employeeId);
                            
                            if (isOvertimeAllowed)
                            {
                                // Get employee's branch ID for overtime calculation
                                var otEmployeeBranchId = shift?.CompanyBranchId ?? emp?.CompanyBranchId ?? Guid.Empty;
                                
                                if (otEmployeeBranchId != Guid.Empty)
                                {
                                    // Get BranchOvertimeSetting for this branch
                                    var branchOtSetting = await _context.BranchOvertimeSettings
                                        .FirstOrDefaultAsync(b => b.CompanyBranchId == otEmployeeBranchId && b.Status == 1);
                                    
                                    if (branchOtSetting != null)
                                    {
                                        // Calculate worked duration
                                        var workedDuration = outTimeLocal.Value - inTimeLocal.Value;
                                        
                                        // Determine overtime type first
                                        string overtimeType;
                                        bool isWeekendOrHoliday = false;
                                        
                                        if (record.DayType == "Holiday")
                                        {
                                            overtimeType = "Holiday";
                                            isWeekendOrHoliday = true;
                                        }
                                        // Check if it's a weekend (using record.DayType to handle configured weekly offs)
                                        else if (record.DayType == "Weekend")
                                        {
                                            overtimeType = "Weekend";
                                            isWeekendOrHoliday = true;
                                        }
                                        // Fallback to day of week check for cases where DayType might not be set correctly
                                        else if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                                        {
                                            overtimeType = "Weekend";
                                            isWeekendOrHoliday = true;
                                        }
                                        else
                                        {
                                            overtimeType = "Weekday";
                                        }
                                        
                                        // Calculate overtime hours
                                        decimal overtimeHours;
                                        
                                        // For weekend off days and holidays: ALL hours worked are considered overtime
                                        if (isWeekendOrHoliday)
                                        {
                                            overtimeHours = (decimal)workedDuration.TotalHours;
                                        }
                                        else
                                        {
                                            // For weekdays: only hours beyond shift duration are overtime
                                            var shiftDuration = shift.EndTime > shift.StartTime
                                                ? shift.EndTime - shift.StartTime
                                                : (new TimeSpan(24, 0, 0) - shift.StartTime) + shift.EndTime;
                                            
                                            if (workedDuration > shiftDuration)
                                            {
                                                var overtime = workedDuration - shiftDuration;
                                                overtimeHours = (decimal)overtime.TotalHours;
                                            }
                                            else
                                            {
                                                // No overtime for weekdays if worked duration <= shift duration
                                                // Skip overtime calculation for this day - don't create/update OT record
                                                overtimeHours = 0;
                                            }
                                        }
                                        
                                        // Only proceed if there are overtime hours to record
                                        if (overtimeHours > 0)
                                        {
                                            
                                            // Check for existing OT record
                                            var existingOt = await _context.OvertimeDailyDetails
                                                .FirstOrDefaultAsync(o => o.EmployeeID == employeeId
                                                                          && o.BranchOTSettingID == branchOtSetting.BranchOvertimeSettingID
                                                                          && o.OverTimeDate == date.Date
                                                                          && o.CheckinMovementID == firstIn.MovementID);
                                            
                                            if (existingOt != null)
                                            {
                                                // Update existing OT record
                                                existingOt.CalculatedOT = overtimeHours;
                                                existingOt.OverTimeType = overtimeType;
                                                existingOt.CheckOutMovementID = lastOut.MovementID;
                                                existingOt.ModifiedDate = DateTime.UtcNow;
                                                _context.OvertimeDailyDetails.Update(existingOt);
                                            }
                                            else
                                            {
                                                // Create new OT record
                                                var newOt = new OvertimeDailyDetail
                                                {
                                                    OvertimeDailyDetailID = Guid.NewGuid(),
                                                    EmployeeID = employeeId,
                                                    BranchOTSettingID = branchOtSetting.BranchOvertimeSettingID,
                                                    CheckinMovementID = firstIn.MovementID,
                                                    CheckOutMovementID = lastOut.MovementID,
                                                    CalculatedOT = overtimeHours,
                                                    RequestStatus = "Pending",
                                                    OverTimeDate = date.Date,
                                                    OverTimeType = overtimeType,
                                                    CreatedDate = DateTime.UtcNow,
                                                    ModifiedDate = DateTime.UtcNow
                                                };
                                                await _context.OvertimeDailyDetails.AddAsync(newOt);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception otEx)
                        {
                            // Log overtime calculation error but don't fail the attendance evaluation
                            Serilog.Log.Warning(otEx, $"Error calculating overtime for EmployeeId: {employeeId}, Date: {date}");
                        }
                    }
                }


                await _context.SaveChangesAsync();


                // ---------------- RETURN STRUCTURED WITH NAVIGATION ----------------
                return await _context.employeeAttendanceDailyDetails
                    .Include(e => e.EmployeeBasicDetails)
                        .ThenInclude(emp => emp.Company)
                    .Include(e => e.Shift)
                    .Where(e => employeeIds.Contains(e.EmployeeId) &&
                                e.AttendanceDate == date.Date &&
                                e.ShiftID == shiftId)
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Nullable object must have a value"))
            {
                // Log the error with more context
                Serilog.Log.Error(ex, $"Nullable error in EvaluateAttendance for ShiftId: {shiftId}, Date: {date}");
                throw new Exception($"Error evaluating attendance: {ex.Message}. Please check that all shift allocations have valid employee and shift data.", ex);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, $"Error in EvaluateAttendance for ShiftId: {shiftId}, Date: {date}");
                throw;
            }
        }

        public async Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(Guid shiftId, DateTime fromDate, DateTime toDate)
        {
            // Validate date range
            if (fromDate > toDate)
            {
                throw new ArgumentException("From date cannot be greater than to date.");
            }
            
            // Limit the date range to prevent performance issues (e.g., max 365 days)
            var daysDifference = (toDate - fromDate).Days;
            if (daysDifference > 365)
            {
                throw new ArgumentException("Date range cannot exceed 365 days.");
            }

            try
            {
                // ---------------- OPTIMIZED: FETCH ALL SHARED DATA ONCE ----------------
                var policy = await _context.AttendencePolicies.FirstOrDefaultAsync();
                if (policy == null)
                    throw new Exception("Attendance policy not configured!");

                // Fetch all shift allocations for the date range once
                var shiftAllocations = await _context.ShiftAllocations
                    .Include(sa => sa.Shift)
                    .Include(sa => sa.EmployeeBasicDetail)
                        .ThenInclude(e => e.Company)
                    .Where(sa => sa.ShiftID.HasValue && 
                                 sa.ShiftID.Value == shiftId && 
                                 sa.EffectiveDate <= toDate &&
                                 sa.EmployeeId.HasValue)
                    .ToListAsync();

                if (!shiftAllocations.Any())
                    return new List<EmployeeAttendanceDailyDetail>();

                // Group by EmployeeId and get the most recent allocation for each employee
                var allocationDict = new Dictionary<Guid, ShiftAllocation>();
                foreach (var sa in shiftAllocations)
                {
                    if (sa.EmployeeId.HasValue && sa.Shift != null && sa.EmployeeBasicDetail != null)
                    {
                        var empId = sa.EmployeeId.Value;
                        if (!allocationDict.ContainsKey(empId) || 
                            sa.EffectiveDate > allocationDict[empId].EffectiveDate)
                        {
                            allocationDict[empId] = sa;
                        }
                    }
                }
                
                var groupedAllocations = allocationDict.Values
                    .Where(sa => sa != null && sa.Shift != null && sa.EmployeeBasicDetail != null)
                    .ToList();

                if (!groupedAllocations.Any())
                    return new List<EmployeeAttendanceDailyDetail>();

                var employeeIds = groupedAllocations
                    .Where(sa => sa.EmployeeId.HasValue)
                    .Select(sa => sa.EmployeeId.Value)
                    .Distinct()
                    .ToList();

                // ---------------- OPTIMIZED: BATCH FETCH ALL DATA FOR DATE RANGE ----------------
                
                // Fetch all employee attendance sources once
                var allEmployeeSourceIds = await _context.EmployeeAttendanceSources
                    .Where(s => employeeIds.Contains(s.EmployeeId))
                    .Select(s => new { s.EmployeeAttendanceSouceId, s.EmployeeId })
                    .ToListAsync();

                var employeeSourceMap = allEmployeeSourceIds
                    .GroupBy(s => s.EmployeeId)
                    .ToDictionary(g => g.Key, g => g.Select(x => x.EmployeeAttendanceSouceId).ToList());

                // Calculate date range in Unix timestamps for all employees (using earliest timezone)
                var minDate = fromDate.Date;
                var maxDate = toDate.Date.AddDays(1).AddTicks(-1);
                
                // Use UTC for movement queries (will filter by employee later)
                var startOfRangeUtc = new DateTimeOffset(minDate, TimeSpan.Zero).ToUnixTimeSeconds();
                var endOfRangeUtc = new DateTimeOffset(maxDate, TimeSpan.Zero).ToUnixTimeSeconds();

                // Batch fetch all movements for all employees in the date range
                var allSourceIds = allEmployeeSourceIds.Select(s => s.EmployeeAttendanceSouceId).Distinct().ToList();
                var allMovements = await _context.EmployeeMovements
                    .Include(m => m.EmployeeAttendanceSource)
                    .Where(m => allSourceIds.Contains(m.EmployeeAttendanceSouceId) &&
                                m.MovementTimeUnix >= startOfRangeUtc &&
                                m.MovementTimeUnix <= endOfRangeUtc)
                    .ToListAsync();

                // Group movements by employee and date
                var movementsByEmployeeAndDate = allMovements
                    .Where(m => m.EmployeeAttendanceSource != null)
                    .GroupBy(m => new { 
                        EmployeeId = m.EmployeeAttendanceSource.EmployeeId,
                        Date = DateTimeOffset.FromUnixTimeSeconds(m.MovementTimeUnix).Date
                    })
                    .ToDictionary(
                        g => g.Key,
                        g => g.ToList()
                    );

                // Batch fetch all leaves for all employees in the date range
                var allLeaves = await _context.LeaveApplys
                    .Include(l => l.LeaveTypeMaster)
                    .Where(l => employeeIds.Contains(l.EmployeeId) &&
                                l.RequestStatus == "Approved" &&
                                l.Startdate.Date <= toDate.Date &&
                                l.Enddate.Date >= fromDate.Date)
                    .ToListAsync();

                // Group leaves by employee and date
                var leavesByEmployeeAndDate = new Dictionary<(Guid EmployeeId, DateTime Date), List<LeaveApply>>();
                foreach (var leave in allLeaves)
                {
                    for (var date = leave.Startdate.Date; date <= leave.Enddate.Date && date <= toDate.Date; date = date.AddDays(1))
                    {
                        if (date >= fromDate.Date)
                        {
                            var key = (leave.EmployeeId, date);
                            if (!leavesByEmployeeAndDate.ContainsKey(key))
                                leavesByEmployeeAndDate[key] = new List<LeaveApply>();
                            leavesByEmployeeAndDate[key].Add(leave);
                        }
                    }
                }

                // Batch fetch weekly offs once
                var weeklyOffDays = await _context.ShiftWeeklyoffs
                    .Where(w => w.ShiftID == shiftId)
                    .Select(w => w.WeeklyOffDay)
                    .ToListAsync();

                // Batch fetch all holidays for all branches in the date range
                var branchIds = groupedAllocations
                    .Select(sa => sa.Shift?.CompanyBranchId ?? sa.EmployeeBasicDetail?.CompanyBranchId ?? Guid.Empty)
                    .Where(id => id != Guid.Empty)
                    .Distinct()
                    .ToList();

                // Calculate holiday date range in Unix timestamps
                var holidayStartUtc = new DateTimeOffset(fromDate.Date, TimeSpan.Zero).ToUnixTimeSeconds();
                var holidayEndUtc = new DateTimeOffset(toDate.Date.AddDays(1).AddTicks(-1), TimeSpan.Zero).ToUnixTimeSeconds();

                var allHolidays = await _context.HolidayMasters
                    .Where(h => branchIds.Contains(h.CompanyBranchId) &&
                                h.Date >= holidayStartUtc && 
                                h.Date <= holidayEndUtc &&
                                h.status == 1)
                    .ToListAsync();

                // Group holidays by branch and date
                var holidaysByBranchAndDate = allHolidays
                    .GroupBy(h => new { 
                        BranchId = h.CompanyBranchId,
                        Date = DateTimeOffset.FromUnixTimeSeconds(h.Date).Date
                    })
                    .ToDictionary(
                        g => g.Key,
                        g => g.ToList()
                    );

                // Batch fetch overtime settings for all branches
                var branchOtSettings = await _context.BranchOvertimeSettings
                    .Where(b => branchIds.Contains(b.CompanyBranchId) && b.Status == 1)
                    .ToDictionaryAsync(b => b.CompanyBranchId, b => b);

                // Batch fetch overtime allowed settings for all employees
                var overtimeAllowedMap = await _context.EmployeeAttendanceSetups
                    .Where(e => employeeIds.Contains(e.EmployeeID))
                    .ToDictionaryAsync(e => e.EmployeeID, e => e.OvertimeAllowed);

                // ---------------- PROCESS ALL DATES IN MEMORY ----------------
                var allResults = new List<EmployeeAttendanceDailyDetail>();
                var recordsToAdd = new List<EmployeeAttendanceDailyDetail>();
                var recordsToUpdate = new List<EmployeeAttendanceDailyDetail>();
                var overtimeRecordsToAdd = new List<OvertimeDailyDetail>();
                var overtimeRecordsToUpdate = new List<OvertimeDailyDetail>();

                // Get existing records for the date range to avoid duplicate queries
                var existingRecords = await _context.employeeAttendanceDailyDetails
                    .Where(e => employeeIds.Contains(e.EmployeeId) &&
                                e.AttendanceDate >= fromDate.Date &&
                                e.AttendanceDate <= toDate.Date &&
                                e.ShiftID == shiftId)
                    .ToListAsync();

                var existingRecordsDict = existingRecords
                    .GroupBy(e => new { e.EmployeeId, Date = e.AttendanceDate.Date })
                    .ToDictionary(g => g.Key, g => g.First());

                // Batch fetch existing overtime records for the date range
                var existingOvertimeRecords = await _context.OvertimeDailyDetails
                    .Where(ot => employeeIds.Contains(ot.EmployeeID) &&
                                ot.OverTimeDate.HasValue &&
                                ot.OverTimeDate.Value.Date >= fromDate.Date &&
                                ot.OverTimeDate.Value.Date <= toDate.Date)
                    .ToListAsync();

                var existingOvertimeDict = existingOvertimeRecords
                    .GroupBy(ot => (ot.EmployeeID, Date: ot.OverTimeDate.Value.Date, ot.BranchOTSettingID, ot.CheckinMovementID))
                    .ToDictionary(g => g.Key, g => g.First());

                // Process each employee for each date
                for (var date = fromDate.Date; date <= toDate.Date; date = date.AddDays(1))
                {
                    foreach (var allocation in groupedAllocations)
                    {
                        if (allocation == null || !allocation.EmployeeId.HasValue)
                            continue;

                        var emp = allocation.EmployeeBasicDetail;
                        var shift = allocation.Shift;
                        var employeeId = allocation.EmployeeId.Value;

                        if (emp == null || shift == null)
                            continue;

                        // Get company timezone
                        var companyTimeZone = SD.Nemo.DAL.Utilities.TimezoneHelper.ResolveTimeZone(emp.Company?.Timezone);

                        // Build day window in company local time
                        var localDayStart = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Unspecified);
                        var localDayEnd = localDayStart.AddDays(1).AddTicks(-1);
                        var attendanceDateLocal = localDayStart;

                        // Convert to UTC for movement queries
                        var startOfDayUtc = TimeZoneInfo.ConvertTimeToUtc(localDayStart, companyTimeZone);
                        var endOfDayUtc = TimeZoneInfo.ConvertTimeToUtc(localDayEnd, companyTimeZone);
                        var startOfDay = new DateTimeOffset(startOfDayUtc, TimeSpan.Zero).ToUnixTimeSeconds();
                        var endOfDay = new DateTimeOffset(endOfDayUtc, TimeSpan.Zero).ToUnixTimeSeconds();

                        // Get movements for this employee and date from pre-fetched data
                        var empMovements = movementsByEmployeeAndDate
                            .Where(kvp => kvp.Key.EmployeeId == employeeId && kvp.Key.Date == date.Date)
                            .SelectMany(kvp => kvp.Value)
                            .Where(m => m.MovementTimeUnix >= startOfDay && m.MovementTimeUnix <= endOfDay)
                            .GroupBy(m => m.MovementID)
                            .Select(g => g.First())
                            .ToList();

                        // Get leaves for this employee and date
                        var leaves = leavesByEmployeeAndDate
                            .Where(kvp => kvp.Key.EmployeeId == employeeId && kvp.Key.Date == date.Date)
                            .SelectMany(kvp => kvp.Value)
                            .ToList();

                        // Get holidays for this branch and date
                        var employeeBranchId = shift?.CompanyBranchId ?? emp?.CompanyBranchId ?? Guid.Empty;
                        var holidays = holidaysByBranchAndDate
                            .Where(kvp => kvp.Key.BranchId == employeeBranchId && kvp.Key.Date == date.Date)
                            .SelectMany(kvp => kvp.Value)
                            .ToList();

                        // Find In and Out movements
                        var firstIn = empMovements
                            .Where(m => m.MovementType.Equals("In", StringComparison.OrdinalIgnoreCase))
                            .OrderBy(m => m.MovementTimeUnix)
                            .FirstOrDefault();

                        var lastOut = empMovements
                            .Where(m => m.MovementType.Equals("Out", StringComparison.OrdinalIgnoreCase))
                            .OrderByDescending(m => m.MovementTimeUnix)
                            .FirstOrDefault();

                        // Fallback logic for In/Out
                        if (firstIn == null && empMovements.Any())
                        {
                            var earliest = empMovements.OrderBy(m => m.MovementTimeUnix).FirstOrDefault();
                            if (earliest != null && (lastOut == null || earliest.MovementID != lastOut.MovementID))
                                firstIn = earliest;
                        }

                        if (lastOut == null && empMovements.Any())
                        {
                            var candidate = empMovements
                                .Where(m => firstIn == null || m.MovementID != firstIn.MovementID)
                                .OrderByDescending(m => m.MovementTimeUnix)
                                .FirstOrDefault();
                            
                            if (candidate != null && (firstIn == null || candidate.MovementTimeUnix > firstIn.MovementTimeUnix))
                                lastOut = candidate;
                        }

                        if (firstIn != null && lastOut != null && firstIn.MovementID == lastOut.MovementID)
                            lastOut = null;

                        long inUnix = firstIn?.MovementTimeUnix ?? 0;
                        long outUnix = lastOut?.MovementTimeUnix ?? 0;

                        // Check for existing record
                        var existingKey = new { EmployeeId = employeeId, Date = attendanceDateLocal.Date };
                        var existingRecord = existingRecordsDict.ContainsKey(existingKey) 
                            ? existingRecordsDict[existingKey] 
                            : null;

                        var record = existingRecord ?? new EmployeeAttendanceDailyDetail
                        {
                            EmployeeAttendanceDailyDetailId = Guid.NewGuid(),
                            EmployeeId = employeeId,
                            ShiftID = shiftId,
                            AttendanceDate = attendanceDateLocal
                        };

                        // Populate values
                        record.InTime = inUnix;
                        record.OutTime = outUnix;

                        var dayOfWeek = date.DayOfWeek.ToString();

                        if (holidays.Any())
                        {
                            // Check if it's an Optional Holiday and employee has check-in/out
                            var optionalHoliday = holidays.FirstOrDefault(h => h.HolidayType == "Optional Holidays");
                            bool hasEmployeeMovement = empMovements.Any() || inUnix > 0 || outUnix > 0;
                            
                            if (optionalHoliday != null && hasEmployeeMovement)
                            {
                                // Optional Holiday with employee attendance - treat as normal weekday
                                record.DayType = "Weekday";
                            }
                            else
                            {
                                // Regular holiday or Optional Holiday without attendance
                                record.DayType = "Holiday";
                                record.DayStatus = "Holiday";
                            }
                        }
                        else if (weeklyOffDays.Contains(dayOfWeek))
                        {
                            record.DayType = "Weekend";
                            record.DayStatus = "Weekend Off";
                        }
                        else
                        {
                            record.DayType = "Weekday";
                        }

                        var inTimeLocal = SD.Nemo.DAL.Utilities.TimezoneHelper.ConvertEpochToLocalTime(inUnix, companyTimeZone);
                        var outTimeLocal = SD.Nemo.DAL.Utilities.TimezoneHelper.ConvertEpochToLocalTime(outUnix, companyTimeZone);

                        var leave = leaves.FirstOrDefault(l => l.EmployeeId == employeeId);

                        if (inTimeLocal.HasValue && outTimeLocal.HasValue)
                        {
                            var totalDuration = (outTimeLocal.Value - inTimeLocal.Value).TotalHours;
                            record.TotalHours = (decimal)totalDuration;
                        }

                        if (record.DayType == "Weekday")
                        {
                            if (leave != null)
                            {
                                record.DayStatus = "Leave";
                            }
                            else if (empMovements.Any())
                            {
                                record.DayStatus = "Present";
                                record.LateIn = 0;
                                record.EarlyOut = 0;
                                record.HalfDays = 0;

                                if (inTimeLocal.HasValue && outTimeLocal.HasValue && shift != null)
                                {
                                    var totalDuration = (outTimeLocal.Value - inTimeLocal.Value).TotalHours;
                                    record.TotalHours = (decimal)totalDuration;

                                    if (record.TotalHours < (decimal)shift.HalfDayDuration.TotalHours)
                                    {
                                        record.HalfDays = 1;
                                        record.DayStatus = "Half Day";
                                        record.LateIn = 0;
                                        record.EarlyOut = 0;
                                    }
                                    else
                                    {
                                        var shiftStartLocal = attendanceDateLocal.Date + shift.StartTime;
                                        var shiftEndLocal = attendanceDateLocal.Date + shift.EndTime;

                                        if (inTimeLocal.Value > shiftStartLocal.Add(shift.StartTimeGracePeriod))
                                        {
                                            record.LateIn = 1;
                                            record.DayStatus = "latein";
                                        }

                                        if (outTimeLocal.Value < shiftEndLocal.Subtract(shift.EndTimeGracePeriod))
                                        {
                                            record.EarlyOut = 1;
                                            // If already latein, keep it; otherwise set to lateout
                                            if (record.LateIn != 1)
                                            {
                                                record.DayStatus = "lateout";
                                            }
                                        }
                                    }
                                }
                                else if (inTimeLocal.HasValue && !outTimeLocal.HasValue)
                                {
                                    if (shift != null)
                                    {
                                        var shiftStartLocal = attendanceDateLocal.Date + shift.StartTime;
                                        if (inTimeLocal.Value > shiftStartLocal.Add(shift.StartTimeGracePeriod))
                                        {
                                            record.LateIn = 1;
                                            record.DayStatus = "Late In";
                                        }
                                    }
                                }
                                else if (!inTimeLocal.HasValue && outTimeLocal.HasValue)
                                {
                                    if (shift != null)
                                    {
                                        var shiftEndLocal = attendanceDateLocal.Date + shift.EndTime;
                                        if (outTimeLocal.Value < shiftEndLocal.Subtract(shift.EndTimeGracePeriod))
                                        {
                                            record.EarlyOut = 1;
                                            record.DayStatus = "Late Out";
                                        }
                                    }
                                }
                            }
                            else
                            {
                                record.DayStatus = "Uninformed Leave";
                                record.TotalHours = 0;
                            }
                        }

                        // Save record
                        if (existingRecord == null)
                            recordsToAdd.Add(record);
                        else
                            recordsToUpdate.Add(record);

                        allResults.Add(record);

                        // Calculate overtime if applicable (collect for bulk operations)
                        // Overtime is calculated for ALL day types (Weekday, Weekend Off, Holiday) when employee has movements
                        if (firstIn != null && lastOut != null && 
                            inTimeLocal.HasValue && outTimeLocal.HasValue && 
                            shift != null)
                        {
                            try
                            {
                                var isOvertimeAllowed = overtimeAllowedMap.ContainsKey(employeeId) && overtimeAllowedMap[employeeId];
                                
                                if (isOvertimeAllowed && employeeBranchId != Guid.Empty && branchOtSettings.ContainsKey(employeeBranchId))
                                {
                                    var branchOtSetting = branchOtSettings[employeeBranchId];
                                    var workedDuration = outTimeLocal.Value - inTimeLocal.Value;
                                    
                                    // Determine overtime type first
                                    string overtimeType;
                                    bool isWeekendOrHoliday = false;
                                    
                                    if (record.DayType == "Holiday")
                                    {
                                        overtimeType = "Holiday";
                                        isWeekendOrHoliday = true;
                                    }
                                    else if (record.DayType == "Weekend")
                                    {
                                        overtimeType = "Weekend";
                                        isWeekendOrHoliday = true;
                                    }
                                    // Fallback to day of week check for cases where DayType might not be set correctly
                                    else if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                                    {
                                        overtimeType = "Weekend";
                                        isWeekendOrHoliday = true;
                                    }
                                    else
                                    {
                                        overtimeType = "Weekday";
                                    }
                                    
                                    // Calculate overtime hours
                                    decimal overtimeHours;
                                    
                                    // For weekend off days and holidays: ALL hours worked are considered overtime
                                    if (isWeekendOrHoliday)
                                    {
                                        overtimeHours = (decimal)workedDuration.TotalHours;
                                    }
                                    else
                                    {
                                        // For weekdays: only hours beyond shift duration are overtime
                                        var shiftDuration = shift.EndTime > shift.StartTime
                                            ? shift.EndTime - shift.StartTime
                                            : (new TimeSpan(24, 0, 0) - shift.StartTime) + shift.EndTime;
                                        
                                        if (workedDuration > shiftDuration)
                                        {
                                            var overtime = workedDuration - shiftDuration;
                                            overtimeHours = (decimal)overtime.TotalHours;
                                        }
                                        else
                                        {
                                            // No overtime for weekdays if worked duration <= shift duration
                                            // Skip overtime calculation for this day - don't create/update OT record
                                            overtimeHours = 0;
                                        }
                                    }
                                    
                                    // Only proceed if there are overtime hours to record
                                    if (overtimeHours > 0)
                                    {
                                        
                                        var overtimeKey = (employeeId, Date: date.Date, branchOtSetting.BranchOvertimeSettingID, firstIn.MovementID);
                                        
                                        var existingOt = existingOvertimeDict.ContainsKey(overtimeKey) 
                                            ? existingOvertimeDict[overtimeKey] 
                                            : null;
                                        
                                        if (existingOt != null)
                                        {
                                            existingOt.CalculatedOT = overtimeHours;
                                            existingOt.OverTimeType = overtimeType;
                                            existingOt.CheckOutMovementID = lastOut.MovementID;
                                            existingOt.ModifiedDate = DateTime.UtcNow;
                                            overtimeRecordsToUpdate.Add(existingOt);
                                        }
                                        else
                                        {
                                            var newOt = new OvertimeDailyDetail
                                            {
                                                OvertimeDailyDetailID = Guid.NewGuid(),
                                                EmployeeID = employeeId,
                                                BranchOTSettingID = branchOtSetting.BranchOvertimeSettingID,
                                                CheckinMovementID = firstIn.MovementID,
                                                CheckOutMovementID = lastOut.MovementID,
                                                CalculatedOT = overtimeHours,
                                                RequestStatus = "Pending",
                                                OverTimeDate = date.Date,
                                                OverTimeType = overtimeType,
                                                CreatedDate = DateTime.UtcNow,
                                                ModifiedDate = DateTime.UtcNow
                                            };
                                            overtimeRecordsToAdd.Add(newOt);
                                        }
                                    }
                                }
                            }
                            catch (Exception otEx)
                            {
                                Serilog.Log.Warning(otEx, $"Error calculating overtime for EmployeeId: {employeeId}, Date: {date}");
                            }
                        }
                    }
                }

                // Bulk save operations
                if (recordsToAdd.Any())
                    await _context.employeeAttendanceDailyDetails.AddRangeAsync(recordsToAdd);
                
                if (recordsToUpdate.Any())
                    _context.employeeAttendanceDailyDetails.UpdateRange(recordsToUpdate);

                if (overtimeRecordsToAdd.Any())
                    await _context.OvertimeDailyDetails.AddRangeAsync(overtimeRecordsToAdd);

                if (overtimeRecordsToUpdate.Any())
                    _context.OvertimeDailyDetails.UpdateRange(overtimeRecordsToUpdate);

                await _context.SaveChangesAsync();

                // Return with navigation properties
                return await _context.employeeAttendanceDailyDetails
                    .Include(e => e.EmployeeBasicDetails)
                        .ThenInclude(emp => emp.Company)
                    .Include(e => e.Shift)
                    .Where(e => employeeIds.Contains(e.EmployeeId) &&
                                e.AttendanceDate >= fromDate.Date &&
                                e.AttendanceDate <= toDate.Date &&
                                e.ShiftID == shiftId)
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, $"Error in EvaluateAttendance for ShiftId: {shiftId}, FromDate: {fromDate}, ToDate: {toDate}");
                throw;
            }
        }

        public async Task<int> GetEmployeesCountInShiftAsync(Guid shiftId, DateTime date)
        {
            // Get employees allocated to the shift for the specific date
            var shiftAllocations = await _context.ShiftAllocations
                .Where(sa => sa.ShiftID.HasValue && 
                             sa.ShiftID.Value == shiftId && 
                             sa.EffectiveDate <= date &&
                             sa.EmployeeId.HasValue)
                .ToListAsync();

            // Group in memory to avoid EF Core translation issues with nullable GroupBy
            var groupedCount = shiftAllocations
                .GroupBy(sa => sa.EmployeeId!.Value)
                .Select(g => g.OrderByDescending(x => x.EffectiveDate).FirstOrDefault())
                .Where(sa => sa != null)
                .Count();

            return groupedCount;
        }




        /// <summary>
        // Correct and Perfect alorithm of Evaluate Attednace Please Dont delete this Code It Refernce code ---------------------------------------
        /// </summary>
        /// <param name="employeeId"></param>
        /// <param name="month"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>


        //        public async Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(Guid shiftId, DateTime date)
        //        {
        //            var policy = await _context.AttendencePolicies.FirstOrDefaultAsync();
        //            if (policy == null)
        //                throw new Exception("Attendance policy not configured!");

        //            var fromDate = date.Date; // 00:00 today
        //            var toDate = fromDate.AddDays(1).AddSeconds(-1); // 23:59:59 today

        //            long startOfDay = new DateTimeOffset(date.Date).ToUnixTimeSeconds();
        //            long endOfDay = new DateTimeOffset(date.Date.AddDays(1).AddTicks(-1)).ToUnixTimeSeconds();
        //            var startOfDay = new DateTimeOffset(fromDate).ToUnixTimeSeconds();
        //            var endOfDay = new DateTimeOffset(toDate).ToUnixTimeSeconds();

        //            Get employees allocated to the shift
        //            var shiftAllocations = await _context.ShiftAllocations
        //                .Include(sa => sa.Shift)
        //                .Include(sa => sa.EmployeeBasicDetail)
        //                .Where(sa => sa.ShiftID == shiftId && sa.EffectiveDate <= date)
        //                .GroupBy(sa => sa.EmployeeId)
        //                .Select(g => g.OrderByDescending(x => x.EffectiveDate).FirstOrDefault())
        //                .ToListAsync();

        //            if (!shiftAllocations.Any())
        //                return new List<EmployeeAttendanceDailyDetail>();

        //            var employeeIds = shiftAllocations.Select(sa => sa.EmployeeId.Value).ToList();

        //            Fetch movement, leave, holiday, and weekly off data
        //           var movements = await _context.EmployeeMovements
        //                   .Include(m => m.EmployeeAttendanceSource)
        //               .Where(m => employeeIds.Contains(m.EmployeeAttendanceSource.EmployeeId) &&
        //                           m.MovementTimeUnix == startOfDay &&
        //                           m.MovementTimeUnix <= endOfDay)
        //               .ToListAsync();

        //            var movements = await (
        //                     from m in _context.EmployeeMovements
        //                     join e in _context.EmployeeAttendanceSources on m.EmployeeAttendanceSouceId equals e.EmployeeAttendanceSouceId
        //                     where employeeIds.Contains(e.EmployeeId)
        //       && m.MovementTimeUnix >= startOfDay
        //       && m.MovementTimeUnix <= endOfDay
        //                     select m
        //             ).ToListAsync();


        //            var movements = await (
        //    from m in _context.EmployeeMovements
        //    join e in _context.EmployeeAttendanceSources
        //        on m.EmployeeAttendanceSouceId equals e.EmployeeAttendanceSouceId
        //    where employeeIds.Contains(e.EmployeeId)
        //        && m.MovementTimeUnix >= startOfDay
        //        && m.MovementTimeUnix <= endOfDay
        //    select new EmployeeMovement
        //    {
        //        MovementID = m.MovementID,
        //        MovementType = m.MovementType,
        //        MovementTimeUnix = m.MovementTimeUnix,
        //        EmployeeAttendanceSouceId = m.EmployeeAttendanceSouceId,
        //        EmployeeAttendanceSource = m.EmployeeAttendanceSource,
        //        EmployeeAttendanceSource = e
        //    }
        //).ToListAsync();





        //            List<LeaveApply> leaves = new();

        //            try
        //            {
        //                leaves = await _context.LeaveApplys
        //                    .Include(l => l.LeaveTypeMaster)
        //                    .Where(l => employeeIds.Contains(l.EmployeeId) &&
        //                                l.RequestStatus == "Approved" &&
        //                                l.Startdate.Date <= date.Date &&
        //                                l.Enddate.Date >= date.Date)
        //                    .ToListAsync();
        //            }
        //            catch (Exception ex)
        //            {
        //                Log the error but don't stop execution
        //                Console.WriteLine($"Leave query failed: {ex.Message}");
        //                leaves = new List<LeaveApply>(); // continue with empty list
        //            }



        //            var holidays = await _context.HolidayMasters
        //                .Where(h => h.Date == startOfDay)
        //                .ToListAsync();

        //            var weeklyOffDays = await _context.ShiftWeeklyoffs
        //                .Where(w => w.ShiftID == shiftId)
        //                .Select(w => w.WeeklyOffDay)
        //                .ToListAsync();

        //            var results = new List<EmployeeAttendanceDailyDetail>();

        //            foreach (var allocation in shiftAllocations)
        //            {
        //                var emp = allocation.EmployeeBasicDetail;
        //                var shift = allocation.Shift;

        //                var empMovements = movements.Where(m => m.EmployeeAttendanceSource.EmployeeId == emp.EmployeeId).ToList();

        //                var firstIn = empMovements
        //                    .Where(m => m.MovementType == "In" || m.MovementType == "IN")
        //                    .OrderBy(m => m.MovementTimeUnix)
        //                    .FirstOrDefault();

        //                var lastOut = empMovements
        //                    .Where(m => m.MovementType == "Out" || m.MovementType == "OUT")
        //                    .OrderByDescending(m => m.MovementTimeUnix)
        //                    .FirstOrDefault();

        //                long inUnix = firstIn?.MovementTimeUnix ?? 0;
        //                long outUnix = lastOut?.MovementTimeUnix ?? 0;



        //                Check existing record
        //               var existingRecord = await _context.employeeAttendanceDailyDetails
        //                   .FirstOrDefaultAsync(a => a.EmployeeId == emp.EmployeeId && a.AttendanceDate == date.Date);

        //                var record = existingRecord ?? new EmployeeAttendanceDailyDetail
        //                {
        //                    EmployeeAttendanceDailyDetailId = Guid.NewGuid(),
        //                    EmployeeId = emp.EmployeeId,
        //                    ShiftID = shift.ShiftID,
        //                    AttendanceDate = date.Date
        //                };

        //                record.InTime = inUnix;
        //                record.OutTime = outUnix;

        //                Determine day type(Holiday, Weekend, or Weekday)
        //                var dayOfWeek = date.DayOfWeek.ToString();

        //                if (holidays.Any(h => h.Date == startOfDay))
        //                {
        //                    record.DayType = "Holiday";
        //                    record.DayStatus = "Holiday";
        //                }
        //                else if (weeklyOffDays.Contains(dayOfWeek))
        //                {
        //                    record.DayType = "Weekend";
        //                    record.DayStatus = "Weekend Off";
        //                }
        //                else
        //                {
        //                    record.DayType = "Weekday";
        //                }
        //                DateTime? inTime = firstIn != null ? DateTimeOffset.FromUnixTimeSeconds(inUnix).UtcDateTime : null;
        //                DateTime? outTime = lastOut != null ? DateTimeOffset.FromUnixTimeSeconds(outUnix).UtcDateTime : null;
        //                Leave Check
        //                var leave = leaves.FirstOrDefault(l => l.EmployeeId == emp.EmployeeId);
        //                if (leave != null)
        //                {
        //                    record.DayStatus = "Leave";
        //                }
        //                else if (empMovements.Any())
        //                {
        //                    record.DayStatus = "Present";

        //                    LateIn check
        //                    if (inTime.HasValue)
        //                    {
        //                        var shiftStart = date.Date + shift.StartTime;
        //                        if (inTime.Value > shiftStart.Add(shift.StartTimeGracePeriod))
        //                        {
        //                            record.LateIn = 1;
        //                            if (policy.LateInToHalfDay > 0 && record.LateIn >= policy.LateInToHalfDay)
        //                                record.HalfDays = 1;
        //                        }
        //                        else
        //                        {
        //                            record.LateIn = 0;
        //                        }

        //                    }

        //                    EarlyOut check
        //                    if (outTime.HasValue)
        //                    {
        //                        var shiftEnd = date.Date + shift.EndTime;
        //                        if (outTime.Value < shiftEnd.Subtract(shift.EndTimeGracePeriod))
        //                        {
        //                            record.EarlyOut = 1;
        //                        }
        //                        else
        //                        {
        //                            record.EarlyOut = 0;
        //                        }
        //                    }

        //                    Total hours calculation
        //                    if (inTime.HasValue && outTime.HasValue)
        //                    {
        //                        var totalDuration = (outTime.Value - inTime.Value).TotalHours;
        //                        record.TotalHours = (decimal)totalDuration;

        //                        if (record.TotalHours < (decimal)shift.HalfDayDuration.TotalHours)
        //                            record.HalfDays = 1;
        //                    }
        //                }
        //                else
        //                {
        //                    No movement → Uninformed Leave
        //                    record.DayStatus = "Uninformed Leave";
        //                    record.TotalHours = 0;
        //                }

        //                Save / update logic
        //                if (existingRecord == null)
        //                    _context.employeeAttendanceDailyDetails.Add(record);
        //                else
        //                    _context.employeeAttendanceDailyDetails.Update(record);

        //                results.Add(record);
        //            }

        //            await _context.SaveChangesAsync();
        //            return results;
        //        }





        /// <summary>
        /// Vansh Code Not Warkable
        /// </summary>
        /// <param name="employeeId"></param>
        /// <param name="month"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>

        //public async Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(List<Guid> shiftIds, DateTime date)
        //{
        //    var policy = await _context.AttendencePolicies.FirstOrDefaultAsync();
        //    if (policy == null)
        //        throw new Exception("Attendance policy not configured!");

        //    // Employees in the selected shifts
        //    var shiftAllocations = await _context.ShiftAllocations
        //        .Include(sa => sa.Shift)
        //        .Include(sa => sa.EmployeeBasicDetail)
        //        .Where(sa => sa.ShiftID.HasValue && shiftIds.Contains(sa.ShiftID.Value) && sa.EffectiveDate <= date)
        //        .GroupBy(sa => sa.EmployeeId)
        //        .Select(g => g.OrderByDescending(x => x.EffectiveDate).FirstOrDefault())
        //        .ToListAsync();

        //    if (!shiftAllocations.Any())
        //        return new List<EmployeeAttendanceDailyDetail>();

        //    var employeeIds = shiftAllocations.Select(sa => sa.EmployeeId.Value).ToList();

        //    // Leaves
        //    var leaves = await _context.LeaveApplys
        //        .Include(l => l.LeaveTypeMaster)
        //        .Where(l => employeeIds.Contains(l.EmployeeId) &&
        //                    l.RequestStatus == "Approved" &&
        //                    l.Startdate.Date <= date.Date &&
        //                    l.Enddate.Date >= date.Date)
        //        .ToListAsync();

        //    // Holidays & week-offs
        //    var startOfDay = new DateTimeOffset(date.Date).ToUnixTimeSeconds();

        //    var holidays = await _context.HolidayMasters
        //        .Where(h => h.Date == startOfDay)
        //        .ToListAsync();

        //    var weeklyOffsList = await _context.ShiftWeeklyoffs
        //        .Where(w => shiftIds.Contains(w.ShiftID))
        //        .Select(w => new { w.ShiftID, w.WeeklyOffDay })
        //        .ToListAsync();

        //    var weeklyOffs = weeklyOffsList
        //        .GroupBy(w => w.ShiftID)
        //        .ToDictionary(g => g.Key, g => g.Select(x => x.WeeklyOffDay).ToList());

        //    var results = new List<EmployeeAttendanceDailyDetail>();

        //    foreach (var allocation in shiftAllocations)
        //    {
        //        var emp = allocation.EmployeeBasicDetail;
        //        var shift = allocation.Shift;

        //        // Determine shift start and end boundary per day considering overnight shifts
        //        DateTime shiftStartDateTime = date.Date + shift.StartTime;
        //        DateTime shiftEndDateTime;

        //        if (shift.EndTime <= shift.StartTime) // Overnight shift
        //        {
        //            shiftEndDateTime = date.Date.AddDays(1) + shift.EndTime;
        //        }
        //        else
        //        {
        //            shiftEndDateTime = date.Date + shift.EndTime;
        //        }

        //        long shiftStartUnix = new DateTimeOffset(shiftStartDateTime).ToUnixTimeSeconds();
        //        long shiftEndUnix = new DateTimeOffset(shiftEndDateTime).ToUnixTimeSeconds();

        //        // Movements for employee within shift boundary
        //        var empMovements = await (from m in _context.EmployeeMovements
        //                                  join e in _context.EmployeeAttendanceSources
        //                                  on m.EmployeeAttendanceSouceId equals e.EmployeeAttendanceSouceId
        //                                  where e.EmployeeId == emp.EmployeeId
        //                                  && m.MovementTimeUnix >= shiftStartUnix
        //                                  && m.MovementTimeUnix <= shiftEndUnix
        //                                  select m).ToListAsync();

        //        var firstIn = empMovements.FirstOrDefault(m => m.MovementType.ToLower() == "in");
        //        var lastOut = empMovements.LastOrDefault(m => m.MovementType.ToLower() == "out");

        //        // Try to find existing record
        //        var record = await _context.employeeAttendanceDailyDetails
        //            .FirstOrDefaultAsync(a => a.EmployeeId == emp.EmployeeId && a.AttendanceDate == date.Date);

        //        if (record == null)
        //        {
        //            record = new EmployeeAttendanceDailyDetail
        //            {
        //                EmployeeAttendanceDailyDetailId = Guid.NewGuid(),
        //                EmployeeId = emp.EmployeeId,
        //                ShiftID = shift.ShiftID,
        //                AttendanceDate = date.Date
        //            };
        //            _context.employeeAttendanceDailyDetails.Add(record);
        //        }
        //        else
        //        {
        //            record.ShiftID = shift.ShiftID; // update shift if changed
        //            _context.employeeAttendanceDailyDetails.Update(record);
        //        }

        //        // Set in/out times
        //        record.InTime = firstIn?.MovementTimeUnix ?? 0;
        //        record.OutTime = lastOut?.MovementTimeUnix ?? 0;

        //        // Determine day type
        //        var dayOfWeek = date.DayOfWeek.ToString();

        //        if (holidays.Any(h => h.Date == startOfDay))
        //        {
        //            record.DayType = "Holiday";
        //            record.DayStatus = "Holiday";
        //        }
        //        else if (weeklyOffs.ContainsKey(shift.ShiftID) && weeklyOffs[shift.ShiftID].Contains(dayOfWeek))
        //        {
        //            record.DayType = "Weekend";
        //            record.DayStatus = "Weekend Off";
        //        }
        //        else
        //        {
        //            record.DayType = "Weekday";
        //        }

        //        DateTime? inTime = firstIn != null ? DateTimeOffset.FromUnixTimeSeconds(record.InTime).UtcDateTime : (DateTime?)null;
        //        DateTime? outTime = lastOut != null ? DateTimeOffset.FromUnixTimeSeconds(record.OutTime).UtcDateTime : (DateTime?)null;

        //        var leave = leaves.FirstOrDefault(l => l.EmployeeId == emp.EmployeeId);

        //        if (leave != null)
        //        {
        //            record.DayStatus = "Leave";
        //        }
        //        else if (empMovements.Any())
        //        {
        //            record.DayStatus = "Present";

        //            bool lateInFlag = false;
        //            bool earlyOutFlag = false;

        //            if (inTime.HasValue)
        //            {
        //                var shiftStart = shiftStartDateTime;
        //                if (inTime.Value > shiftStart.Add(shift.StartTimeGracePeriod))
        //                {
        //                    lateInFlag = true;
        //                    record.LateIn = 1;
        //                }
        //                else
        //                {
        //                    record.LateIn = 0;
        //                }
        //            }

        //            if (outTime.HasValue)
        //            {
        //                var shiftEnd = shiftEndDateTime;
        //                if (outTime.Value < shiftEnd.Subtract(shift.EndTimeGracePeriod))
        //                {
        //                    earlyOutFlag = true;
        //                    record.EarlyOut = 1;
        //                }
        //                else
        //                {
        //                    record.EarlyOut = 0;
        //                }
        //            }

        //            if (inTime.HasValue && outTime.HasValue)
        //            {
        //                var totalDuration = (outTime.Value - inTime.Value).TotalHours;
        //                record.TotalHours = (decimal)totalDuration;

        //                // If late in or early out is marked, HalfDays should not be marked
        //                if (lateInFlag || earlyOutFlag)
        //                {
        //                    record.HalfDays = 0;
        //                }
        //                else if ((decimal)totalDuration < (decimal)shift.HalfDayDuration.TotalHours)
        //                {
        //                    // If total hours less than half day duration, mark half day.
        //                    record.HalfDays = 1;

        //                    // When half day is marked, LateIn and EarlyOut should be cleared
        //                    record.LateIn = 0;
        //                    record.EarlyOut = 0;
        //                }
        //                else
        //                {
        //                    record.HalfDays = 0;
        //                }
        //            }
        //        }
        //        else
        //        {
        //            record.DayStatus = "Uninformed Leave";
        //            record.TotalHours = 0;
        //        }

        //        results.Add(record);
        //    }

        //    await _context.SaveChangesAsync();
        //    return results;
        //}

        public async Task<List<AttendanceDtos>> EvaluateMonthlyAttendanceByEmployee(Guid employeeId, int month, int year)
        {
            var policy = await _context.AttendencePolicies.FirstOrDefaultAsync();
            if (policy == null)
                throw new Exception("Attendance policy not configured!");

            var employee = await _context.EmployeeBasicDetails
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

            if (employee == null)
                throw new Exception("Employee not found.");

            var existingPolicies = await _context.EmployeeAttendencepolicies
                .Where(p => p.EmployeeId == employeeId && p.Month == month && p.Year == year)
                .ToListAsync();

            var results = new List<AttendanceDtos>();
            var policiesToSave = new List<EmployeeAttendencepolicy>();

            int totalLateCount = 0;
            int totalEarlyCount = 0;

            int daysInMonth = DateTime.DaysInMonth(year, month);
            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(year, month, day);

                var startOfDay = new DateTimeOffset(date.Date).ToUnixTimeSeconds();
                var endOfDay = new DateTimeOffset(date.Date.AddDays(1).AddTicks(-1)).ToUnixTimeSeconds();

                var empMovements = await _context.EmployeeMovements
                    //.Include(em => em.Shift)
                    .Where(m => m.EmployeeAttendanceSource.EmployeeBasicDetail.EmployeeId == employeeId &&
                                m.MovementTimeUnix >= startOfDay &&
                                m.MovementTimeUnix <= endOfDay)
                    .ToListAsync();

                var shiftAllocation = await _context.ShiftAllocations
           .AsNoTracking()
           .Include(sa => sa.Shift)
           .Where(sa => sa.EmployeeId == employeeId && sa.EffectiveDate.Date <= date.Date)
           .OrderByDescending(sa => sa.EffectiveDate)
           .FirstOrDefaultAsync();

                var shift = shiftAllocation?.Shift;


                var leave = await _context.LeaveApplys
                    .Include(l => l.LeaveTypeMaster)
                    .Where(l => l.EmployeeId == employeeId &&
                                l.RequestStatus == "Approved" &&
                                l.Startdate.Date <= date.Date &&
                                l.Enddate.Date >= date.Date)
                    .FirstOrDefaultAsync();

                var firstIn = empMovements
               .Where(m => m.MovementType == "In")
                 .Select(m => DateTimeOffset.FromUnixTimeSeconds(m.MovementTimeUnix)
                                .ToOffset(TimeSpan.FromHours(5.5))
                                .DateTime)
                 .OrderBy(t => t)
                .FirstOrDefault();


                var lastOut = empMovements
                 .Where(m => m.MovementType == "Out")
                .Select(m => DateTimeOffset.FromUnixTimeSeconds(m.MovementTimeUnix)
                                .ToOffset(TimeSpan.FromHours(5.5))
                                .DateTime)
                  .OrderByDescending(t => t)
                 .FirstOrDefault();



                //var shift = empMovements.FirstOrDefault()?.Shift;

                var dto = new AttendanceDtos
                {
                    EmployeeId = employee.EmployeeId,
                    EmployeeName = employee.EmployeeFirstName,
                    Date = date,
                    Status = "Present",
                    IsLateIn = false,
                    IsEarlyOut = false,
                    HalfDays = 0,
                    Leaves = 0,
                    SalaryDeductionDays = 0
                };

                if (leave != null)
                {
                    dto.Status = leave.LeaveTypeMaster?.LeaveTypeName ?? "Leave";
                    results.Add(dto);
                    continue;
                }

                if (shift != null)
                {
                    var shiftStart = date.Date + shift.StartTime;
                    var shiftEnd = date.Date + shift.EndTime;

                    if (firstIn != default && firstIn > shiftStart.Add(shift.StartTimeGracePeriod))
                    {
                        dto.IsLateIn = true;
                        totalLateCount++;
                        dto.Status = "Late In";
                    }

                    if (lastOut != default && lastOut < shiftEnd.Subtract(shift.EndTimeGracePeriod))
                    {
                        dto.IsEarlyOut = true;
                        totalEarlyCount++;
                        dto.Status = dto.Status == "Late In" ? "Late & Early Out" : "Early Out";
                    }
                }

                if (empMovements.Count == 0 && leave == null)
                {
                    dto.Status = "Uninformed Leave";
                    dto.SalaryDeductionDays = policy.UninformedLeaveDeduction;
                }

                results.Add(dto);
            }

            int halfDaysFromLate = totalLateCount / policy.LateInToHalfDay;
            int halfDaysFromEarly = totalEarlyCount / policy.EarlyOutToHalfDay;
            int totalHalfDays = halfDaysFromLate + halfDaysFromEarly;
            int totalLeavesFromHalfDays = totalHalfDays / policy.HalfDaysToLeave;
            foreach (var r in results)
            {
                r.HalfDays = totalHalfDays;
                r.Leaves = totalLeavesFromHalfDays;
            }

            int totalSalaryDeductionFromUninformedLeave = results
        .Where(r => r.Status == "Uninformed Leave")
        .Sum(r => r.SalaryDeductionDays);

            int totalSalaryDeductionFromHalfDays = totalHalfDays / policy.HalfDaysToLeave;

            int totalSalaryDeduction = totalSalaryDeductionFromUninformedLeave + totalSalaryDeductionFromHalfDays;

            var existingPolicy = existingPolicies.FirstOrDefault();
            if (existingPolicy != null)
            {
                existingPolicy.LateIn = totalLateCount;
                existingPolicy.EarlyOut = totalEarlyCount;
                existingPolicy.HalfDays = totalHalfDays;
                existingPolicy.Leaves = totalLeavesFromHalfDays;
                existingPolicy.SalaryDeductionDays = totalSalaryDeduction;

                _context.EmployeeAttendencepolicies.Update(existingPolicy);
            }
            else
            {
                var empPolicy = new EmployeeAttendencepolicy
                {
                    EmployeeId = employee.EmployeeId,
                    Month = month,
                    Year = year,
                    LateIn = totalLateCount,
                    EarlyOut = totalEarlyCount,
                    HalfDays = totalHalfDays,
                    Leaves = totalLeavesFromHalfDays,
                     SalaryDeductionDays = totalSalaryDeduction
                };
                policiesToSave.Add(empPolicy);
            }

            if (policiesToSave.Any())
            {
                await _context.EmployeeAttendencepolicies.AddRangeAsync(policiesToSave);
            }

            await _context.SaveChangesAsync();

            return results;
        }

        public async Task<List<EmployeeMovement>> EmployeeDailySummary(Guid? companyBranchId = null)
        {
            var Employee = await _context.EmployeeMovements
                                       .Include(em => em.EmployeeAttendanceSource.EmployeeBasicDetail)
                                       .ThenInclude(M => M.Manager)
                                       .Include(em => em.EmployeeAttendanceSource.AttendenceSource)
                                       .Where(em =>
                                             companyBranchId == null ||
                                             em.EmployeeAttendanceSource.EmployeeBasicDetail.CompanyBranchId == companyBranchId)
                                       .ToListAsync();
            return Employee;
        }


        public async Task<List<EmployeeMovement>> GetEmployeeMovementsByManagerIdAsync(Guid managerId)
        {
            return await _context.EmployeeMovements
                .AsNoTracking()
                .AsSplitQuery()
                .Include(em => em.EmployeeAttendanceSource)
                    .ThenInclude(eas => eas.EmployeeBasicDetail)
                        .ThenInclude(ebd => ebd.Manager)
                .Include(em => em.EmployeeAttendanceSource)
                    .ThenInclude(eas => eas.AttendenceSource)
                .Where(em => em.EmployeeAttendanceSource.EmployeeBasicDetail.ManagerId == managerId)
                .OrderByDescending(em => em.MovementTimeUnix)
                .ToListAsync();
        }
        //////// Holiday Master  
        public async Task AddholidayMaster(HolidayMaster master)
        {
            await _context.HolidayMasters.AddAsync(master);
            await _context.SaveChangesAsync();
        }

        public async Task<List<HolidayMaster>> BulkCreateHolidayMaster(List<HolidayMaster> masters)
        {
            if (masters == null || !masters.Any())
            {
                return new List<HolidayMaster>();
            }

            await _context.HolidayMasters.AddRangeAsync(masters);
            await _context.SaveChangesAsync();

            return masters;
        }


        public async Task<HolidayMaster> GetAllmasterbyid(Guid id)
        {
            return await _context.HolidayMasters.FindAsync(id);
        }



        public async Task<HolidayMaster> GetAttendanceSetupByIdAsync(Guid id)
        {
            var data = await _context.HolidayMasters
                .Include(a => a.CompanyBranch)
                .FirstOrDefaultAsync(a => a.HolidayId == id);
            return data;
        }

        public async Task<IEnumerable<HolidayMaster>> GetAlHolidayMAsterAsync(Guid? companyBranchId = null)
        {
            var query = _context.HolidayMasters
                .AsNoTracking()
                .Include(em => em.CompanyBranch)
                .AsQueryable();

            if (companyBranchId.HasValue)
            {
                query = query.Where(h => h.CompanyBranchId == companyBranchId.Value);
            }

            return await query
                .OrderBy(h => h.Date)
                .ToListAsync();
        }


        public async Task UpdateHolidayMasterAsync(HolidayMaster master)
        {
            _context.HolidayMasters.Update(master);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteholidayMaster(Guid id)
        {
            var master = await _context.HolidayMasters.FindAsync(id);
            if (master != null)
            {
                _context.HolidayMasters.Remove(master);
                await _context.SaveChangesAsync();
            }
        }

        //RegularizationType Master

        public async Task AddRegularizationTypeMaster(RegularizationTypeMaster master)
        {
            await _context.RegularizationTypeMasters.AddAsync(master);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateRegularizationTypeMaster(RegularizationTypeMaster master)
        {
            _context.RegularizationTypeMasters.Update(master);
            await _context.SaveChangesAsync();
        }


        public async Task<RegularizationTypeMaster> GetARegularizationTypeMasterid(Guid id)
        {
            return await _context.RegularizationTypeMasters.FindAsync(id);
        }


        public async Task<List<RegularizationTypeMaster>> GetRegularizationTypeMaster()
        {
            var master = await _context.RegularizationTypeMasters.ToListAsync();
            return master;
        }





        //AttendanceRegularizationRequest

        public async Task AddRegularizationRequest(AttendanceRegularizationRequest Request)
        {
            await _context.AttendanceRegularizationRequests.AddAsync(Request);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<AttendanceRegularizationRequest>> GetAllRegularizationRequest()
        {
            return await _context.AttendanceRegularizationRequests
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.EmployeeBasicDetails)
                .Include(x => x.RegularizationTypeMasters)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<AttendanceRegularizationRequest>> GetRegularizationRequestByEmployeeId(Guid employeeId)
        {
            return await _context.AttendanceRegularizationRequests
                .AsNoTracking()
                .AsSplitQuery()
                .Where(x => x.EmployeeId == employeeId)
                .Include(x => x.EmployeeBasicDetails)
                .Include(x => x.RegularizationTypeMasters)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<AttendanceRegularizationRequest>> GetRegularizationRequestByManagerId(Guid managerId)
        {
            return await _context.AttendanceRegularizationRequests
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.EmployeeBasicDetails)
                .Include(x => x.RegularizationTypeMasters)
                .Where(x => x.EmployeeBasicDetails.ManagerId == managerId)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }

        public async Task<AttendanceRegularizationRequest> GetRegularizationRequestByIdAsync(Guid requestId)
        {
            return await _context.AttendanceRegularizationRequests
                .FirstOrDefaultAsync(r => r.RegularizationRequestId == requestId);
        }

        public async Task UpdateRegularizationRequestAsync(AttendanceRegularizationRequest request)
        {
            _context.AttendanceRegularizationRequests.Update(request);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateEmployeeAttendanceFromRegularizationAsync(AttendanceRegularizationRequest request)
        {
            var attendanceRecords = await _context.employeeAttendanceDailyDetails
                .Where(a => a.EmployeeId == request.EmployeeId &&
                            a.AttendanceDate >= request.StartDate &&
                            a.AttendanceDate <= request.EndDate)
                .ToListAsync();

            foreach (var record in attendanceRecords)
            {
                if (request.CheckType.Equals("In", StringComparison.OrdinalIgnoreCase))
                {
                    record.InTime = new DateTimeOffset(request.Time).ToUnixTimeSeconds();
                }
                else if (request.CheckType.Equals("Out", StringComparison.OrdinalIgnoreCase))
                {
                    record.OutTime = new DateTimeOffset(request.Time).ToUnixTimeSeconds();
                }

                // Optional: update total working hours if both In and Out are valid
                if (record.InTime > 0 && record.OutTime > record.InTime)
                {
                    var totalSeconds = record.OutTime - record.InTime;
                    record.TotalHours = Math.Round(totalSeconds / 3600m, 2);
                }

                _context.employeeAttendanceDailyDetails.Update(record);
            }
            await _context.SaveChangesAsync();
        }
        //Leave Master--------
        public async Task AddLeaveMasterAsync(LeaveTypeMaster leave)
        {
            await _context.LeaveTypeMasters.AddAsync(leave);
            await _context.SaveChangesAsync();
        }

        public async Task<List<LeaveTypeMaster>> GetAllLeaveMasterAsync()
        {
            var leave = await _context.LeaveTypeMasters
                .AsNoTracking()
                .OrderBy(l => l.LeaveTypeName)
                .ToListAsync();
            return leave;
        }

        public async Task<LeaveTypeMaster> GetAllLeaveMasterbyid(Guid id)
        {
            var data = await _context.LeaveTypeMasters.Include(e => e.CompanyBranch)
                .FirstOrDefaultAsync(l => l.LeaveTypeMasterId == id);

            return data;
        }

        public async Task UpdateLeaveMasterAsync(LeaveTypeMaster master)
        {
            _context.LeaveTypeMasters.Update(master);
            await _context.SaveChangesAsync();
        }


       

        public async Task<CompanyBranch> GetBranchByIdAsync(Guid branchId)
        {
            return await _context.CompanyBranches
                        .FirstOrDefaultAsync(x => x.Id == branchId);
        }


        public async Task<List<CompanyBranch>> GetAllBranchesAsync()
        {
            return await _context.CompanyBranches.ToListAsync();
        }

        //Employee  Dashboard/
        public async Task<List<AttendanceRegularizationRequest>> GetAlllEmployeeDashboard()
        {
            var approve = await _context.AttendanceRegularizationRequests
                 .Include(a => a.EmployeeBasicDetails)
                 .ThenInclude(e => e.Manager)
                 .ThenInclude(ctc => ctc.LeaveTypeMasters)
                 .Include(a => a.RegularizationTypeMasters)
                 .ToListAsync();
            return approve;
        }

        //leaveappy


        public async Task<List<EmployeeBasicDetail>> GetAllEmployeesAsync()
        {
            return await _context.EmployeeBasicDetails.ToListAsync();
        }

        public async Task<EmployeeBasicDetail> GetEmployeeByIdAsync(Guid employeeId)
        {
            return await _context.EmployeeBasicDetails
                .Include(e => e.Company)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        }

        public async Task<EmployeeleaveDetail> GetEmployeeLeaveDetailsAsync(Guid employeeId, Guid leaveTypeId, Guid financialYearId)
        {
            var data = await _context.EmployeeleaveDetails
                .FirstOrDefaultAsync(x => x.EmployeeId == employeeId
                                       && x.LeaveYearId == leaveTypeId);
            return data;
        }




        public async Task<int> GetTotalLeavesAppliedThisMonthAsync(Guid employeeId, Guid leaveTypeMasterId, int month, int year)
        {
            return await _context.LeaveApplys
                .Where(l => l.EmployeeId == employeeId
                            && l.LeaveTypeMasterId == leaveTypeMasterId
                            && l.Startdate.Month == month
                            && l.Startdate.Year == year
                            && l.RequestStatus != "Rejected")
                .SumAsync(l => Microsoft.EntityFrameworkCore.SqlServerDbFunctionsExtensions.DateDiffDay(EF.Functions, l.Startdate, l.Enddate) + 1);
        }



        public async Task<List<LeaveTypeMaster>> GetAllLeaveTypesAsync()
        {
            return await _context.LeaveTypeMasters.ToListAsync();
        }

        public async Task<List<LeaveApply>> GetAllLeaveApplications()
        {
            var data = await _context.LeaveApplys
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.EmployeeBasicDetails)
                .Include(x => x.LeaveTypeMaster)
                .OrderByDescending(x => x.Startdate)
                .ToListAsync();
            return data;
        }

        public async Task AddLeaveApplyAsync(LeaveApply apply)
        {
            await _context.LeaveApplys.AddAsync(apply);
            await _context.SaveChangesAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }
        public async Task<List<LeaveApply>> GetRejectedLeavesByEmployeeIdAsync(Guid employeeId)
        {
            return await _context.LeaveApplys
                .Where(x => x.EmployeeId == employeeId && (x.RequestStatus == "Rejected" || x.RequestStatus == "Approved"))
                .ToListAsync();
        }



        public async Task UpdateEmployeeLeaveDetailsAsync(EmployeeleaveDetail leaveDetail)
        {
            _context.EmployeeleaveDetails.Update(leaveDetail);
            await _context.SaveChangesAsync();
        }

        public async Task<LeaveApply> GetLeaveApplicationById(Guid LeaveApplyId)
        {
            var data = await _context.LeaveApplys
                .Include(x => x.EmployeeBasicDetails)
                .Include(x => x.LeaveTypeMaster)
                .FirstOrDefaultAsync(x => x.LeaveApplyId == LeaveApplyId);
            return data;
        }

        public async Task<EmployeeleaveDetail> AddLeaveDetailsAsync(EmployeeleaveDetail entity)
        {
            _context.EmployeeleaveDetails.Add(entity);
            await _context.SaveChangesAsync();

            // Optionally, use .Include for related data if needed
            await _context.Entry(entity).Reference(e => e.EmployeeBasicDetail).LoadAsync();
            await _context.Entry(entity).Reference(e => e.LeaveTypeMaster).LoadAsync();

            return entity;
        }

        public async Task<List<EmployeeleaveDetail>> AddLeaveDetailsBulkAsync(List<EmployeeleaveDetail> entities)
        {
            if (entities == null || !entities.Any())
            {
                return new List<EmployeeleaveDetail>();
            }

            await _context.EmployeeleaveDetails.AddRangeAsync(entities);
            await _context.SaveChangesAsync();

            return entities;
        }


        public async Task<List<LeaveApply>> GetEmployeeLeaveDetails(Guid employeeId, Guid? leaveYearId = null)
        {
            var query = _context.LeaveApplys
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.EmployeeBasicDetails)
                .Include(x => x.LeaveTypeMaster)
                .Where(x => x.EmployeeId == employeeId);

            // Filter by LeaveYearId if provided
            if (leaveYearId.HasValue && leaveYearId.Value != Guid.Empty)
            {
                // Join with EmployeeleaveDetail to filter by LeaveYearId
                query = query.Where(la => _context.EmployeeleaveDetails
                    .Any(eld => eld.EmployeeId == la.EmployeeId 
                        && eld.LeaveTypeMasterId == la.LeaveTypeMasterId 
                        && eld.LeaveYearId == leaveYearId.Value));
            }

            var data = await query
                .OrderByDescending(x => x.Startdate)
                .ToListAsync();

            return data;
        }


        public async Task<bool> UpdateLeaveRequestStatusAsync(Guid id, string newStatus)
        {
            var leaveRequest = await _context.LeaveApplys.FirstOrDefaultAsync(e => e.LeaveApplyId == id);
            if (leaveRequest == null)
                return false;

            decimal leaveDays = (decimal)((leaveRequest.Enddate - leaveRequest.Startdate).TotalDays + 1);

            leaveRequest.RequestStatus = newStatus;
            _context.LeaveApplys.Update(leaveRequest);

            var leaveDetails = await _context.EmployeeleaveDetails
                .FirstOrDefaultAsync(ld => ld.EmployeeId == leaveRequest.EmployeeId
                                        && ld.LeaveTypeMasterId == leaveRequest.LeaveTypeMasterId);

            if (leaveDetails != null)
            {
                if (newStatus.Equals("approved", StringComparison.OrdinalIgnoreCase))
                {
                    leaveDetails.Availed = (leaveDetails.Availed ?? 0) + leaveDays;
                    leaveDetails.TotalApplied = (leaveDetails.TotalApplied ?? 0) - leaveDays;
                }
                else if (newStatus.Equals("rejected", StringComparison.OrdinalIgnoreCase))
                {
                    leaveDetails.TotalApplied = (leaveDetails.TotalApplied ?? 0) - leaveDays;
                    leaveDetails.TotalAvailable = (leaveDetails.TotalAvailable ?? 0) + leaveDays;
                }

                leaveDetails.ModifiedDate = DateTime.Now;
                _context.EmployeeleaveDetails.Update(leaveDetails);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task AddEmployeeLeaveDetailsAsync(EmployeeleaveDetail leaveDetail)
        {
            await _context.EmployeeleaveDetails.AddAsync(leaveDetail);
            await _context.SaveChangesAsync();
        }

        public async Task<Guid?> GetLeaveTypeIdByNameAsync(string leaveTypeName)
        {
            var leaveType = await _context.LeaveTypeMasters
                                .FirstOrDefaultAsync(x => x.LeaveTypeName == leaveTypeName);

            return leaveType?.LeaveTypeMasterId;
        }



        ///leaveapply


        public async Task<List<LeaveApply>> GetleaveRequestsByManagerIdAsync(Guid managerId)
        {
            var laonRequests = await _context.LeaveApplys
                .AsNoTracking()
                .AsSplitQuery()
                .Include(r => r.EmployeeBasicDetails)
                .Include(x => x.LeaveTypeMaster)
                .Where(r => r.EmployeeBasicDetails.ManagerId == managerId && r.RequestStatus == "Pending")
                .OrderByDescending(r => r.Startdate)
                .ToListAsync();
            return laonRequests;
        }




        public async Task<List<LeaveApply>> GetAllLeaveAction()
        {
            var data = await _context.LeaveApplys
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.EmployeeBasicDetails)
                .Include(x => x.LeaveTypeMaster)
                .Where(x => x.RequestStatus == "Approved" || x.RequestStatus == "Rejected")
                .OrderByDescending(x => x.Startdate)
                .ToListAsync();
            return data;
        }



        //Employeeleavedeyail 

        public async Task Addleavedetails(EmployeeleaveDetail leavedetail)
        {
            await _context.EmployeeleaveDetails.AddAsync(leavedetail);
            await _context.SaveChangesAsync();
        }

        public async Task<List<EmployeeleaveDetail>> GetAllLeavedetails()
        {
            var data = await _context.EmployeeleaveDetails
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.EmployeeBasicDetail)
                .Include(x => x.LeaveYear)
                .Include(x => x.LeaveTypeMaster)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
            return data;
        }

        public async Task<List<EmployeeleaveDetail>> GetAllLeavedetailsbyEmployeeid(Guid Employeeid)
        {
            var data = await _context.EmployeeleaveDetails
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.EmployeeBasicDetail)
                .Include(x => x.LeaveYear)
                .Include(x => x.LeaveTypeMaster)
                .Where(x => x.EmployeeId == Employeeid)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
            return data;
        }

        public async Task<List<EmployeeleaveDetail>> GetAllLeavedetailsbyEmployeeLeaveDetailId(Guid employeeleaveDetailID)
        {
            var data = await _context.EmployeeleaveDetails
                .Include(x => x.EmployeeBasicDetail)
                .Include(x => x.LeaveYear)
                .Include(x => x.LeaveTypeMaster)
                .Where(x => x.EmployeeleaveDetailID == employeeleaveDetailID)
                .ToListAsync();

            return data;
        }

        public async Task<EmployeeleaveDetail> GetLeaveDetailByIdAsync(Guid id)
        {
            return await _context.EmployeeleaveDetails.FindAsync(id);
        }

        public async Task UpdateLeaveDetailsAsync(EmployeeleaveDetail leaveDetail)
        {
            _context.EmployeeleaveDetails.Update(leaveDetail);
            await _context.SaveChangesAsync();
        }


        public async Task<EmployeeleaveDetail?> GetEmployeeLeaveDetailByIdAsync(Guid employeeId, Guid leaveTypeId)
        {
            return await _context.EmployeeleaveDetails
                .Include(x => x.EmployeeBasicDetail) 
                .Include(x => x.LeaveYear)          
                .Include(x => x.LeaveTypeMaster)    
                .FirstOrDefaultAsync(x => x.EmployeeId == employeeId
                                       && x.LeaveTypeMasterId == leaveTypeId);
        }




        public async Task<List<DailyAttendanceDto>> GetEmployeeAttendanceSummaryAsync(Guid employeeId, string month, string year)
        {
            if (!int.TryParse(year, out int yearInt))
                throw new ArgumentException("Year must be numeric like '2024'");
            if (!DateTime.TryParseExact(month, "MMMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedMonth))
                throw new ArgumentException("Month name must be full English month like 'July', 'August'");

            int monthInt = parsedMonth.Month;
            var fromDate = new DateTime(yearInt, monthInt, 1);
            var toDate = fromDate.AddMonths(1).AddDays(-1);


            var employeeDetails = await _context.EmployeeBasicDetails
                .Include(e => e.Company)
                .Where(e => e.EmployeeId == employeeId)
                .Select(e => new
                {
                    e.EmployeeFirstName,
                    e.EmployeeLastName,
                    e.EmployeeCode,
                    e.Company.Timezone
                })
                .FirstOrDefaultAsync();


            if (employeeDetails == null)
                throw new Exception("Employee not found");

            var dailyRecords = await _context.employeeAttendanceDailyDetails
                .Include(d => d.Shift)
                .Where(d => d.EmployeeId == employeeId && d.AttendanceDate >= fromDate && d.AttendanceDate <= toDate)
                .OrderBy(d => d.AttendanceDate)
                .ToListAsync();

            var leaves = await _context.LeaveApplys
        .Include(l => l.LeaveTypeMaster)
        .Where(l => l.EmployeeId == employeeId &&
                    l.RequestStatus == "Approved" &&
                    l.Startdate.Date <= toDate &&
                    l.Enddate.Date >= fromDate)
        .ToListAsync();

            // 📌 Load Holiday list for month
            //var holidays = await _context.HolidayMasters
            //    .Where(h => DateTimeOffset.FromUnixTimeSeconds(h.Date).UtcDateTime.Date >= fromDate.Date &&
            //                DateTimeOffset.FromUnixTimeSeconds(h.Date).UtcDateTime.Date <= toDate.Date)
            //    .ToListAsync();

            // Step 1: Load all holidays for that year (or month)
            var holidayList = await _context.HolidayMasters
                .Where(h => h.HolidayYear == year)   // Optional filter
                .ToListAsync();

            // Step 2: Convert & filter in memory (LINQ-to-Objects)
            // Note: Holiday dates are stored as Unix seconds (long). When they were saved
            // the local timezone offset was applied, so converting using UtcDateTime can
            // shift the date (e.g., IST midnight becomes previous UTC day). Use local time
            // and precompute to a hashset for fast lookups.
            var holidayDates = holidayList
                .Select(h => DateTimeOffset.FromUnixTimeSeconds(h.Date).ToLocalTime().Date)
                .Where(d => d >= fromDate.Date && d <= toDate.Date)
                .ToHashSet();


            // 📌 Get employee's shift allocation for the month/year
            // Get the most recent shift allocation that is effective on or before the month
            var shiftAllocation = await _context.ShiftAllocations
                .Include(sa => sa.Shift)
                .Where(sa => sa.EmployeeId == employeeId && 
                            sa.EffectiveDate <= toDate &&
                            sa.Status == 1) // Active status
                .OrderByDescending(sa => sa.EffectiveDate)
                .FirstOrDefaultAsync();

            // Check if shift exists
            bool hasShift = shiftAllocation != null && shiftAllocation.ShiftID.HasValue && shiftAllocation.Shift != null;
            Guid? shiftId = hasShift ? shiftAllocation.ShiftID : null;
            string shiftName = hasShift ? shiftAllocation.Shift.ShiftName : "N/A";

            // 📌 Load Weekly Offs for employee's shift (if shift exists)
            HashSet<string> weeklyOffDays = new HashSet<string>();
            if (hasShift && shiftId.HasValue)
            {
                var weeklyOffs = await _context.ShiftWeeklyoffs
                    .Where(w => w.ShiftID == shiftId.Value)
                    .Select(w => w.WeeklyOffDay)
                    .ToListAsync();
                
                weeklyOffDays = new HashSet<string>(weeklyOffs, StringComparer.OrdinalIgnoreCase);
            }

            // Helper function to convert DayOfWeek to string format used in database
            string GetDayOfWeekString(DayOfWeek dayOfWeek)
            {
                return dayOfWeek switch
                {
                    DayOfWeek.Sunday => "Sunday",
                    DayOfWeek.Monday => "Monday",
                    DayOfWeek.Tuesday => "Tuesday",
                    DayOfWeek.Wednesday => "Wednesday",
                    DayOfWeek.Thursday => "Thursday",
                    DayOfWeek.Friday => "Friday",
                    DayOfWeek.Saturday => "Saturday",
                    _ => dayOfWeek.ToString()
                };
            }

            // Get approved overtime data for this employee for the month
            var approvedOvertimeData = await _context.OvertimeDailyDetails
                .Where(ot => ot.EmployeeID == employeeId &&
                            ot.OverTimeDate.HasValue &&
                            ot.OverTimeDate.Value.Date >= fromDate.Date &&
                            ot.OverTimeDate.Value.Date <= toDate.Date &&
                            ot.RequestStatus == "Approved")
                .Select(ot => new
                {
                    Date = ot.OverTimeDate.Value.Date,
                    CalculatedOT = ot.CalculatedOT,
                    RevisedCalculatedOT = ot.RevisedCalculatedOT
                })
                .ToListAsync();

            // Create a dictionary for quick lookup: Date -> OvertimeHours
            var overtimeLookup = approvedOvertimeData
                .GroupBy(ot => ot.Date)
                .ToDictionary(g => g.Key, g => g.First().RevisedCalculatedOT > 0 
                    ? g.First().RevisedCalculatedOT 
                    : g.First().CalculatedOT);

            var result = new List<DailyAttendanceDto>();

            // Optionally loop through every day in range and fill missing (absent) days:
            for (var date = fromDate; date <= toDate; date = date.AddDays(1))
            {
                var rec = dailyRecords.FirstOrDefault(r => r.AttendanceDate.Date == date.Date);

                string status;

                if (rec != null)
                {
                    status = rec.DayStatus;
                }
                else
                {
                    // If no shift is assigned, show N/A
                    if (!hasShift)
                    {
                        status = "N/A";
                    }
                    else
                    {
                        // Holiday Check
                        bool isHoliday = holidayDates.Contains(date.Date);

                        if (isHoliday)
                        {
                            status = "Holiday";
                        }
                        else
                        {
                            // Weekly off check - use shift's weekly off days from database
                            string dayOfWeekString = GetDayOfWeekString(date.DayOfWeek);
                            bool isWeeklyOff = weeklyOffDays.Contains(dayOfWeekString);

                            if (isWeeklyOff)
                            {
                                status = "Weekly Off";
                            }
                            else
                            {
                                // Leave check
                                bool hasLeave = leaves.Any(l =>
                                    l.Startdate.Date <= date.Date &&
                                    l.Enddate.Date >= date.Date);

                                status = hasLeave ? "Leave" : "Absent";
                            }
                        }
                    }
                }



                // Convert epoch to local timezone using common utility
                var companyTimezone = employeeDetails?.Timezone;
                var inTimeLocal = SD.Nemo.DAL.Utilities.TimezoneHelper.ConvertEpochToLocalTime(rec?.InTime ?? 0, companyTimezone);
                var outTimeLocal = SD.Nemo.DAL.Utilities.TimezoneHelper.ConvertEpochToLocalTime(rec?.OutTime ?? 0, companyTimezone);
                
                string firstIn = inTimeLocal.HasValue
                    ? inTimeLocal.Value.ToString("hh:mm tt")
                    : "Not Available";
                string lastOut = outTimeLocal.HasValue
                    ? outTimeLocal.Value.ToString("hh:mm tt")
                    : "Not Available";
                string totalHours = rec != null && rec.TotalHours > 0
                    ? TimeSpan.FromHours((double)rec.TotalHours).ToString(@"hh\:mm")
                    : "Not Available";

                // Get approved overtime hours for this date
                decimal? approvedOvertimeHours = null;
                if (overtimeLookup.ContainsKey(date.Date))
                {
                    approvedOvertimeHours = overtimeLookup[date.Date];
                }

                result.Add(new DailyAttendanceDto
                {
                    Date = date,
                    Status = status,
                    FirstIn = firstIn,
                    LastOut = lastOut,
                    TotalHours = totalHours,
                    EmployeeName = employeeDetails.EmployeeFirstName + " " + employeeDetails.EmployeeLastName,
                    EmployeeCode = employeeDetails.EmployeeCode,
                    ApprovedOvertimeHours = approvedOvertimeHours,
                    ShiftName = rec?.Shift?.ShiftName ?? "Not Assigned",
                    LateIn = rec?.LateIn ?? 0,
                    EarlyOut = rec?.EarlyOut ?? 0,
                    HalfDays = rec?.HalfDays ?? 0
                });
            }
            return result;
        }

        public async Task<Dictionary<Guid, List<DailyAttendanceDto>>> GetTeamAttendanceSummaryAsync(Guid managerId, string month, string year)
        {
            var teamMemberIds = await _context.EmployeeBasicDetails
                .Where(e => e.ManagerId == managerId)
                .Select(e => e.EmployeeId)
                .ToListAsync();

            if (!teamMemberIds.Contains(managerId))
            {
                teamMemberIds.Add(managerId);
            }

            var attendanceSummary = new Dictionary<Guid, List<DailyAttendanceDto>>();

            foreach (var employeeId in teamMemberIds)
            {
                var attendance = await GetEmployeeAttendanceSummaryAsync(employeeId, month, year);
                attendanceSummary[employeeId] = attendance;
            }

            return attendanceSummary;
        }

        public async Task<string> SaveEmployeeMonthlyAttendanceAsync(Guid employeeId, string month, string year, Guid? BranchOTSettingID = null)
        {
            var dailyAttendanceList = await GetEmployeeAttendanceSummaryAsync(employeeId, month, year);

            var policy = await _context.AttendencePolicies.FirstOrDefaultAsync();
            if (policy == null)
                throw new Exception("Attendance policy not defined");

            // First, accumulate all LateIn and EarlyOut counts across all days
            int totalLateIn = 0;
            int totalEarlyOut = 0;
            // Initialize total half days (excluding those already counted from LateIn/EarlyOut)
            double totalHalfDays = 0;

            foreach (var day in dailyAttendanceList)
            {
                // Increment late/early counters
                if (day.LateIn == 1) totalLateIn++;
                if (day.EarlyOut == 1) totalEarlyOut++;

                // Accumulate half days for the current day, but exclude those already counted from LateIn/EarlyOut
                // When LateIn=1, the daily record sets HalfDays=1 (line 1174), which would cause double counting
                // Similarly for EarlyOut. We only count half days that are NOT from late in or early out.
                // Note: HalfDays can also be set from insufficient hours (line 1191), which should be counted.
                bool isHalfDayFromLateIn = day.LateIn == 1 && policy.LateInToHalfDay > 0;
                bool isHalfDayFromEarlyOut = day.EarlyOut == 1 && policy.EarlyOutToHalfDay > 0;
                
                if (!isHalfDayFromLateIn && !isHalfDayFromEarlyOut)
                {
                    totalHalfDays += day.HalfDays;
                }
            }

            // Convert LateIn to half days based on policy (after accumulating all counts)
            double halfDayCountFromLateIn = 0;
            if (policy.LateInToHalfDay > 0 && totalLateIn > 0)
            {
                halfDayCountFromLateIn = (double)totalLateIn / policy.LateInToHalfDay;
            }

            // Convert EarlyOut to half days based on policy (after accumulating all counts)
            double halfDayCountFromEarlyOut = 0;
            if (policy.EarlyOutToHalfDay > 0 && totalEarlyOut > 0)
            {
                halfDayCountFromEarlyOut = (double)totalEarlyOut / policy.EarlyOutToHalfDay;
            }

            // Total half days from all sources
            double totalHalfDayCount = halfDayCountFromLateIn + halfDayCountFromEarlyOut + totalHalfDays;

            // Convert total half days into full absence equivalents based on policy
            double absencesFromHalfDays = totalHalfDayCount / policy.HalfDaysToLeave;

            // Round to nearest 0.1 for your example (e.g., 1.7)
            double roundedAbsences = Math.Round(absencesFromHalfDays, 1);

            // Calculate absent days from half days
            int absentDaysFromHalfDays = (int)Math.Floor(roundedAbsences);

            // Original absent days count from dailyAttendanceList.Status == "Absent" or "Uninformed Leave"
            int originalAbsentDays = dailyAttendanceList.Count(d => d.Status == "Absent" || d.Status == "Uninformed Leave");

            // Combine both to get total absent days
            var absentDays = originalAbsentDays + absentDaysFromHalfDays;
            // Recalculate attendance counts based on updated daily statuses
            var holidays = dailyAttendanceList.Count(d => d.Status == "Holiday");
            var weeklyOffs = dailyAttendanceList.Count(d => d.Status == "Weekly Off" || d.Status == "Weekend Off" || d.Status == "Weekend");
            var leaves = dailyAttendanceList.Count(d => d.Status == "Leave");

            // Derive present days only from explicit Present status (do not treat offs/holidays as present)
            var presentDays = dailyAttendanceList.Count(d => d.Status == "Present");
            int totalDaysInMonth = dailyAttendanceList.Count;
            if (!int.TryParse(year, out int yearInt))
                throw new ArgumentException("Year must be numeric like '2024'");
            if (!DateTime.TryParseExact(month, "MMMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedMonth))
                throw new ArgumentException("Month name must be full English month like 'July', 'November', etc.");

            int monthInt = parsedMonth.Month;
            var fromDate = new DateTime(yearInt, monthInt, 1);
            var toDate = fromDate.AddMonths(1).AddDays(-1);

            decimal totalWeeklyOvertime = 0;
            decimal totalWeeklyOffOvertime = 0;

            // Insert OT details if BranchOTSettingID is provided
            if (BranchOTSettingID.HasValue && BranchOTSettingID != Guid.Empty)
            {
                var OverTimeMonthlyDetail = new OverTimeMonthlyDetail
                {
                    OverTimeMonthlyDetailID = Guid.NewGuid(),
                    AttendanceMonth = month,
                    AttendanceYear = year,
                    EmployeeID = employeeId,
                    TotalOTHoursInMonth = totalWeeklyOvertime,
                    TotalWeekofOTHoursInMonth = totalWeeklyOffOvertime,
                    ProvidedTotalOTHoursInMonth = totalWeeklyOvertime,
                    ProvidedTotalWeekofOTHoursInMonth = totalWeeklyOffOvertime,
                    BranchOTSettingID = BranchOTSettingID.Value,
                };
                _context.OverTimeMonthlyDetails.Add(OverTimeMonthlyDetail);
            }

            // Upsert monthly attendance (update existing row if present)
            var employeeAttendance = await _context.EmployeeAttendances
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId &&
                                          e.AttendanceMonth == month &&
                                          e.AttendanceYear == year);

            // Preserve existing CompOffDays value, or use 0 if new record
            decimal compOffDays = employeeAttendance?.CompOffDays ?? 0;

            if (employeeAttendance == null)
            {
                employeeAttendance = new EmployeeAttendance
                {
                    EmployeeAttendanceId = Guid.NewGuid(),
                    EmployeeId = employeeId,
                    AttendanceMonth = month,
                    AttendanceYear = year,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = "System"
                };
                _context.EmployeeAttendances.Add(employeeAttendance);
            }

            // WorkingDays = TotalDays in a month - Holidays - WeekOffDays - CompOffDays
            employeeAttendance.WorkingDays = totalDaysInMonth - holidays - weeklyOffs - compOffDays;
            employeeAttendance.PresentDays = presentDays;
            employeeAttendance.AbsentDays = absentDays;
            employeeAttendance.Holidays = holidays;
            employeeAttendance.WeekOffDays = weeklyOffs;
            employeeAttendance.LeavesAvailed = leaves;
            employeeAttendance.CompOffDays = compOffDays;
            employeeAttendance.ArrearDays = 0;
            employeeAttendance.NormalDayOvertime = totalWeeklyOvertime;
            employeeAttendance.WeekOfDayOvetime = totalWeeklyOffOvertime;
            // TotalDaysPayable = TotalDays in a month - AbsentDays
            employeeAttendance.TotalDaysPayable = totalDaysInMonth - absentDays;
            employeeAttendance.Status = 1;
            employeeAttendance.LeaveYearId = null;
            employeeAttendance.ModifiedBy = "System";
            employeeAttendance.ModifiedDate = DateTime.UtcNow;

            var pendingLeaves = await _context.LeaveApplys
                 .Where(l => l.EmployeeId == employeeId &&
                   (l.RequestStatus == "Pending" || l.RequestStatus == "Pending (Probation Period)"))
                     .ToListAsync();

            foreach (var leave in pendingLeaves)
            {
                leave.RequestStatus = "Rejected";
            }

            var pendingRegularizations = await _context.AttendanceRegularizationRequests
                  .Where(r => r.EmployeeId == employeeId &&
                   (r.RequestStatus == "Pending" || r.RequestStatus == "Pending (Probation Period)"))
                       .ToListAsync();

            foreach (var reg in pendingRegularizations)
            {
                reg.RequestStatus = "Rejected";
                reg.ModifiedBy = "System";
                reg.ModifiedDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return "Attendance Saved Successfully and Pending Requests Rejected";
        }


        public async Task<List<EmployeeAttendance>> GetEmployeeMonthlyAttendanceListAsync(Guid employeeId, string month, string year)
        {
            var attendanceData = await _context.EmployeeAttendances
                   .Include(e => e.EmployeeBasicDetail)
                   .Where(e => e.EmployeeId == employeeId && e.AttendanceMonth == month && e.AttendanceYear == year)
                   .ToListAsync();
            return attendanceData;
        }

        /// <summary>
        /// Gets distinct month and year combinations from EmployeeAttendances table
        /// This method retrieves all unique month and year combinations from the EmployeeAttendances table
        /// </summary>
        /// <returns>List of distinct month and year DTOs</returns>
        public async Task<List<MonthYearDTO>> GetEmployeeAttendanceDistinctMonthYearAsync()
        {
            // Query to get distinct month and year combinations from EmployeeAttendances table
            // Using GroupBy for better EF Core translation to SQL
            var distinctMonthYear = await (from e in _context.EmployeeAttendances
                                           where e.AttendanceMonth != null && e.AttendanceYear != null
                                           group e by new { e.AttendanceMonth, e.AttendanceYear } into g
                                           select new MonthYearDTO
                                           {
                                               Month = g.Key.AttendanceMonth,
                                               SalaryYear = g.Key.AttendanceYear
                                           })
                                          .OrderBy(x => x.SalaryYear)
                                          .ThenBy(x => x.Month)
                                          .ToListAsync();

            return distinctMonthYear;
        }

        public async Task<List<MonthYearDTO>> GetEmployeeDailyAttendanceDistinctMonthYearAsync(Guid employeeId)
        {
            // Query to get distinct month and year combinations from employeeAttendanceDailyDetails table for a specific employee
            var distinctMonthYear = await _context.employeeAttendanceDailyDetails
                .Where(e => e.EmployeeId == employeeId)
                .Select(e => new
                {
                    Month = e.AttendanceDate.Month,
                    Year = e.AttendanceDate.Year
                })
                .Distinct()
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .Select(x => new MonthYearDTO
                {
                    Month = x.Month.ToString(),
                    SalaryYear = x.Year.ToString()
                })
                .ToListAsync();

            return distinctMonthYear;
        }


        public async Task<string> SaveAllEmployeesMonthlyAttendanceParallelAsync(string month, string year)
        {
            var allEmployees = await _context.EmployeeBasicDetails
                                    .Select(e => e.EmployeeId)
                                    .ToListAsync();

            var employeeAttendanceList = new List<EmployeeAttendance>();

            foreach (var employeeId in allEmployees)
            {
                var dailyAttendanceList = await GetEmployeeAttendanceSummaryAsync(employeeId, month, year);

                if (dailyAttendanceList == null || !dailyAttendanceList.Any())
                    continue;

                var presentDays = dailyAttendanceList.Count(d => d.Status == "Present");
                // Include "Uninformed Leave" in absent days count
                var absentDays = dailyAttendanceList.Count(d => d.Status == "Absent" || d.Status == "Uninformed Leave");
                var holidays = dailyAttendanceList.Count(d => d.Status == "Holiday");
                var weeklyOffs = dailyAttendanceList.Count(d => d.Status == "Weekly Off" || d.Status == "Weekend Off" || d.Status == "Weekend");
                var leaves = dailyAttendanceList.Count(d => d.Status == "Leave");
                int totalDaysInMonth = dailyAttendanceList.Count;
                int compOffDays = 0; // CompOffDays value, can be set from employeeAttendance if exists

                var employeeAttendance = new EmployeeAttendance
                {
                    EmployeeAttendanceId = Guid.NewGuid(),
                    EmployeeId = employeeId,
                    AttendanceMonth = month,
                    AttendanceYear = year,
                    // WorkingDays = TotalDays in a month - Holidays - WeekOffDays - CompOffDays
                    WorkingDays = totalDaysInMonth - holidays - weeklyOffs - compOffDays,
                    PresentDays = presentDays,
                    AbsentDays = absentDays,
                    Holidays = holidays,
                    WeekOffDays = weeklyOffs,
                    LeavesAvailed = leaves,
                    CompOffDays = compOffDays,
                    ArrearDays = 0,
                    // TotalDaysPayable = TotalDays in a month - AbsentDays
                    TotalDaysPayable = totalDaysInMonth - absentDays,
                    Status = 1,
                    LeaveYearId = null,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = "System",
                    ModifiedBy = "System",
                };

                employeeAttendanceList.Add(employeeAttendance);

                var pendingLeaves = await _context.LeaveApplys
                .Where(l => l.EmployeeId == employeeId &&
                  (l.RequestStatus == "Pending" || l.RequestStatus == "Pending (Probation Period)"))
                    .ToListAsync();

                foreach (var leave in pendingLeaves)
                {
                    leave.RequestStatus = "Rejected";

                }

                var pendingRegularizations = await _context.AttendanceRegularizationRequests
                      .Where(r => r.EmployeeId == employeeId &&
                       (r.RequestStatus == "Pending" || r.RequestStatus == "Pending (Probation Period)"))
                           .ToListAsync();

                foreach (var reg in pendingRegularizations)
                {
                    reg.RequestStatus = "Rejected";
                    reg.ModifiedBy = "System";
                    reg.ModifiedDate = DateTime.UtcNow;
                }
            }

            try
            {
                if (employeeAttendanceList.Any())
                {
                    await _context.EmployeeAttendances.AddRangeAsync(employeeAttendanceList);
                    await _context.SaveChangesAsync();
                    return "Attendance Saved Successfully";
                }
                else
                {
                    return "No attendance data to save.";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message} | Inner: {ex.InnerException?.Message}";
            }
        }


        public async Task<List<EmployeeAttendance>> GetAttendanceByMonthYearAsync(string month, string year)
        {
            var data = await _context.EmployeeAttendances
                     .Include(e => e.EmployeeBasicDetail)
                .Where(e => e.AttendanceMonth == month && e.AttendanceYear == year)
                .OrderBy(e => e.EmployeeId)
                .ToListAsync();

            return data;
        }


        public async Task<List<Guid>> GetTeamMemberIdsAsync(Guid managerId)
        {
            return await _context.EmployeeBasicDetails
                .Where(e => e.ManagerId == managerId)
                .Select(e => e.EmployeeId)
                .ToListAsync();
        }


        public async Task<bool> UpdateEmployeeLeaveCountsAsync(Guid employeeId, Guid leaveTypeMasterId, DateTime startDate, DateTime endDate)
        {
            var leaveDetail = await _context.EmployeeleaveDetails
                .FirstOrDefaultAsync(x => x.EmployeeId == employeeId && x.LeaveTypeMasterId == leaveTypeMasterId);

            if (leaveDetail == null)
                return false;

            var leaveDays = (decimal)((endDate - startDate).TotalDays + 1);
            if ((leaveDetail.TotalAvailable ?? 0) < leaveDays)
            {
                throw new InvalidOperationException("Leave apply failed: Not enough leave balance.");
            }
            leaveDetail.TotalApplied = (leaveDetail.TotalApplied ?? 0) + leaveDays;
            leaveDetail.TotalAvailable = (leaveDetail.TotalAvailable ?? 0) - leaveDays;
            leaveDetail.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        //--------------HR Dashboard______________________

        public async Task<HrRegisterEmployeeDto> RegisterByHr(HrRegisterEmployeeDto model)
        {
            var existingUser = await _context.Employees
                .FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower());


            var newEmployee = new Employee
            {
                FirstName = model.FirstName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                TenantSchema = "default"
            };

            var passwordHasher = new PasswordHasher<Employee>();
            newEmployee.PasswordHash = passwordHasher.HashPassword(newEmployee, model.Password ?? "Nemo@123");

            _context.Employees.Add(newEmployee);
            await _context.SaveChangesAsync();

            return model;
        }

        public async Task<List<HrRegisterEmployeeDto>> GetEmployeesAsync()
        {
            var employees = await _context.Employees
                .Select(e => new HrRegisterEmployeeDto
                {
                    FirstName = e.FirstName,
                    Email = e.Email,
                    PhoneNumber = e.PhoneNumber,
                    Password = null
                })
                .ToListAsync();

            return employees;
        }


        public async Task<List<HrRegisterEmployeeDto>> RegisterByHrBulk(List<HrRegisterEmployeeDto> models)
        {
            if (models == null || !models.Any())
                throw new ArgumentException("Employee list is empty.");

            var emails = models.Select(m => m.Email.ToLower()).ToList();
            var existingUsers = await _context.Employees
                .Where(u => emails.Contains(u.Email.ToLower()))
                .Select(u => u.Email.ToLower())
                .ToListAsync();

            var newEmployeesList = models
                .Where(m => !existingUsers.Contains(m.Email.ToLower()))
                .Select(m =>
                {
                    var employee = new Employee
                    {
                        FirstName = m.FirstName,
                        Email = m.Email,
                        PhoneNumber = m.PhoneNumber,
                        TenantSchema = "default"
                    };

                    var passwordHasher = new PasswordHasher<Employee>();
                    employee.PasswordHash = passwordHasher.HashPassword(employee, m.Password ?? "Nemo@123");

                    return employee;
                })
                .ToList();

            if (newEmployeesList.Any())
            {
                await _context.BulkInsertAsync(newEmployeesList);
            }

            return newEmployeesList.Select(e => new HrRegisterEmployeeDto
            {
                FirstName = e.FirstName,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber
            }).ToList();
        }


        //personaldetails
        public async Task<Guid> SaveBasicDetailTempAsync(EmployeeBasicdetaildto basicDetailDto, string submittedBy)
        {
            if (basicDetailDto == null)
                throw new ArgumentNullException(nameof(basicDetailDto));

            var temp = new EmployeeTempBatch();

            var jsonObj = new { BasicDetail = basicDetailDto };
            temp.SubmittedDataJson = JsonSerializer.Serialize(jsonObj);

            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;
            temp.EmployeeId = basicDetailDto.EmployeeId;

            _context.EmployeeTempBatches.Add(temp);
            await _context.SaveChangesAsync();

            return temp.TempBatchId;
        }

        public async Task<Guid> SaveEmployeeDetailsTempAsync(EmployeeCombinedDetailDto employeeDetailDto, string submittedBy)
        {
            if (employeeDetailDto == null)
                throw new ArgumentNullException(nameof(employeeDetailDto));

            var temp = new EmployeeTempBatch();

            temp.SubmittedDataJson = JsonSerializer.Serialize(employeeDetailDto);

            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;
            temp.EmployeeId = employeeDetailDto.BasicDetail.EmployeeId;

            _context.EmployeeTempBatches.Add(temp);
            await _context.SaveChangesAsync();
            return temp.TempBatchId;
        }



        public async Task<bool> UpdateBasicDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBasicdetaildto basicDetailDto, string modifiedBy)
        {
            if (basicDetailDto == null)
                throw new ArgumentNullException(nameof(basicDetailDto));

            var existingBatch = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId &&
                            t.SubmittedDataJson.Contains("\"BasicDetail\":"))
                .OrderByDescending(t => t.SubmittedDate)
                .FirstOrDefaultAsync();

            if (existingBatch == null)
                return false;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var existingData = JsonSerializer.Deserialize<EmployeeCombinedDetailDto>(
                existingBatch.SubmittedDataJson, options
            ) ?? new EmployeeCombinedDetailDto();

            existingData.BasicDetail = basicDetailDto;

            existingBatch.SubmittedDataJson = JsonSerializer.Serialize(existingData);
            existingBatch.Status = "Pending";
            existingBatch.SubmittedBy = modifiedBy;
            existingBatch.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(existingBatch);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> UpdatepersonalDetailTempByEmployeeIdAsync(Guid employeeId, EmployeePersonalDetailsDto personalDetailDto, string modifiedBy)
        {
            if (personalDetailDto == null)
                throw new ArgumentNullException(nameof(personalDetailDto));

            var existingBatch = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId &&
                            t.SubmittedDataJson.Contains("\"PersonalDetail\":"))
                .OrderByDescending(t => t.SubmittedDate)
                .FirstOrDefaultAsync();

            if (existingBatch == null)
                return false;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var existingData = JsonSerializer.Deserialize<EmployeeCombinedDetailDto>(
                existingBatch.SubmittedDataJson, options
            ) ?? new EmployeeCombinedDetailDto();

            existingData.PersonalDetail = personalDetailDto;

            existingBatch.SubmittedDataJson = JsonSerializer.Serialize(existingData);
            existingBatch.Status = "Pending";
            existingBatch.SubmittedBy = modifiedBy;
            existingBatch.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(existingBatch);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdatecontactDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeContactDetailsDto contactDetailDto, string modifiedBy)
        {
            if (contactDetailDto == null)
                throw new ArgumentNullException(nameof(contactDetailDto));

            var existingBatch = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId &&
                            t.SubmittedDataJson.Contains("\"contactDetails\":"))
                .OrderByDescending(t => t.SubmittedDate)
                .FirstOrDefaultAsync();

            if (existingBatch == null)
                return false;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var existingData = JsonSerializer.Deserialize<EmployeeCombinedDetailDto>(
                existingBatch.SubmittedDataJson, options
            ) ?? new EmployeeCombinedDetailDto();

            existingData.contactDetails = contactDetailDto;

            existingBatch.SubmittedDataJson = JsonSerializer.Serialize(existingData);
            existingBatch.Status = "Pending";
            existingBatch.SubmittedBy = modifiedBy;
            existingBatch.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(existingBatch);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateAddressDetailTempByEmployeeIdAsync(Guid employeeId,  AddressDetailRequestsDto addressDetailDto, string modifiedBy)
        {
            if (addressDetailDto == null)
                throw new ArgumentNullException(nameof(addressDetailDto));

            var existingBatch = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId &&
                            t.SubmittedDataJson.Contains("\"addressDetailRequests\":"))
                .OrderByDescending(t => t.SubmittedDate)
                .FirstOrDefaultAsync();

            if (existingBatch == null)
                return false;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var existingData = JsonSerializer.Deserialize<EmployeeCombinedDetailDto>(
                                   existingBatch.SubmittedDataJson, options
                               ) ?? new EmployeeCombinedDetailDto();

            existingData.addressDetailRequests = new List<AddressDetailRequestsDto> { addressDetailDto };

     
            existingBatch.SubmittedDataJson = JsonSerializer.Serialize(existingData, options);
            existingBatch.Status = "Pending";
            existingBatch.SubmittedBy = modifiedBy;
            existingBatch.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(existingBatch);
            await _context.SaveChangesAsync();

            return true;
        }

       public async Task<string> UpdateFamilyDetailTempByEmployeeIdAsync(Guid employeeId, List<EmployeeFamilyDetailsDto> familyDetailDto, string modifiedBy)

        {
            if (familyDetailDto == null)
                throw new ArgumentNullException(nameof(familyDetailDto));

            var existingBatch = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId &&
                            t.SubmittedDataJson.Contains("\"employeeFamilyDetailsDto\":"))
                .OrderByDescending(t => t.SubmittedDate)
                .FirstOrDefaultAsync();

            if (existingBatch == null)
                return "No existing batch found for the given employee.";

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var existingData = JsonSerializer.Deserialize<EmployeeCombinedDetailDto>(
                existingBatch.SubmittedDataJson, options
            ) ?? new EmployeeCombinedDetailDto();

            if (existingData.employeeFamilyDetailsDto == null)
                existingData.employeeFamilyDetailsDto = new List<EmployeeFamilyDetailsDto>();

            existingData.employeeFamilyDetailsDto = familyDetailDto;

            existingBatch.SubmittedDataJson = JsonSerializer.Serialize(existingData);
            existingBatch.Status = "Pending";
            existingBatch.SubmittedBy = modifiedBy;
            existingBatch.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(existingBatch);
            await _context.SaveChangesAsync();

            return "Family detail updated successfully.";
        }



        public async Task<string> UpdateFamilycontactDetailTempByEmployeeIdAsync(Guid employeeId, List<EmployeeContactDetaalFamilyDto> contactfamilydto, string modifiedBy)
        {
            if (contactfamilydto == null)
                throw new ArgumentNullException(nameof(contactfamilydto));

            var existingBatch = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId &&
                            t.SubmittedDataJson.Contains("\"contactfamilydto\":"))
                .OrderByDescending(t => t.SubmittedDate)
                .FirstOrDefaultAsync();

            if (existingBatch == null)
                return "No existing batch found for the given employee.";

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var existingData = JsonSerializer.Deserialize<EmployeeCombinedDetailDto>(
                existingBatch.SubmittedDataJson, options
            ) ?? new EmployeeCombinedDetailDto(); 

            existingData.contactfamilydto = contactfamilydto;

            existingBatch.SubmittedDataJson = JsonSerializer.Serialize(existingData);
            existingBatch.Status = "Pending";
            existingBatch.SubmittedBy = modifiedBy;
            existingBatch.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(existingBatch);
            await _context.SaveChangesAsync();

            return "Family detail updated successfully.";
        }



       public async Task<string> UpdateEmployeeIdentificationProofsDtoTempByEmployeeIdAsync(Guid employeeId, List<EmployeeIdentificationProofsDto> IdentificationProofs, string modifiedBy)
        {
            if (IdentificationProofs == null)
                throw new ArgumentNullException(nameof(IdentificationProofs));

            var existingBatch = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId &&
                            t.SubmittedDataJson.Contains("\"IdentificationProofs\":"))
                .OrderByDescending(t => t.SubmittedDate)
                .FirstOrDefaultAsync();

            if (existingBatch == null)
                return "No existing batch found for the given employee.";

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var existingData = JsonSerializer.Deserialize<EmployeeCombinedDetailDto>(
                existingBatch.SubmittedDataJson, options
            ) ?? new EmployeeCombinedDetailDto();

            existingData.IdentificationProofs = IdentificationProofs;

            existingBatch.SubmittedDataJson = JsonSerializer.Serialize(existingData);
            existingBatch.Status = "Pending";
            existingBatch.SubmittedBy = modifiedBy;
            existingBatch.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(existingBatch);
            await _context.SaveChangesAsync();

            return "Family detail updated successfully.";
        }






        public async Task<List<EmployeeBasicdetaildto>> GetEmployeeBasicDetailsByIdAsync(Guid employeeId)
        {
            var tempBatches = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId)
                .OrderByDescending(t => t.SubmittedDate)
                .ToListAsync();

            List<EmployeeBasicdetaildto> employeeDetails = new List<EmployeeBasicdetaildto>();

            foreach (var batch in tempBatches)
            {
                if (!string.IsNullOrEmpty(batch.SubmittedDataJson))
                {
                    try
                    {
                        if (batch.SubmittedDataJson.TrimStart().StartsWith("["))
                        {
                            var details = JsonSerializer.Deserialize<List<EmployeeBasicdetaildto>>(batch.SubmittedDataJson);
                            if (details != null)
                            {
                                foreach (var detail in details)
                                {
                                    if (IsValidBasicDetail(detail))
                                    {
                                        detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                        employeeDetails.Add(detail);
                                    }
                                }
                            }
                        }
                        else
                        {
                            using var doc = JsonDocument.Parse(batch.SubmittedDataJson);

                            if (doc.RootElement.TryGetProperty("BasicDetail", out var basicElement))
                            {
                                var detail = basicElement.Deserialize<EmployeeBasicdetaildto>();
                                if (detail != null && IsValidBasicDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                            else
                            {
                                var detail = JsonSerializer.Deserialize<EmployeeBasicdetaildto>(batch.SubmittedDataJson);
                                if (detail != null && IsValidBasicDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                    }
                }
            }

            return employeeDetails;
        }

        private bool IsValidBasicDetail(EmployeeBasicdetaildto detail)
        {
            return !string.IsNullOrEmpty(detail.EmployeeFirstName)
                   || !string.IsNullOrEmpty(detail.EmployeeLastName)
                   || detail.DateOfJoining != null
                   || detail.DateOfExit != null
                   || detail.DesignationId != Guid.Empty
                   || detail.DepartmentId != Guid.Empty
                   || detail.CompanyId != Guid.Empty
                   || detail.CompanyBranchId != Guid.Empty;
        }



        public async Task<List<EmployeeCombinedDetailDto>> GetEmployeeTempDetailsByIdAsync(Guid employeeId)
        {
            var employeeDetails = new List<EmployeeCombinedDetailDto>();

            //var batches = await _context.EmployeeTempBatches
            //    .Where(x => x.EmployeeId == employeeId)
            //    .ToListAsync();

            var batches = await _context.EmployeeTempBatches
           .Where(x => x.EmployeeId == employeeId && !string.IsNullOrWhiteSpace(x.SubmittedDataJson))
           .ToListAsync();


            foreach (var batch in batches)
            {
                if (!string.IsNullOrWhiteSpace(batch.SubmittedDataJson))
                {
                    var detail = JsonSerializer.Deserialize<EmployeeCombinedDetailDto>(batch.SubmittedDataJson);

                    if (detail != null
                        && (detail.BasicDetail != null
                            || detail.PersonalDetail != null
                            || detail.addressDetailRequests != null
                            || detail.contactDetails != null
                            || detail.contactfamilydto != null
                            || (detail.IdentificationProofs != null && detail.IdentificationProofs.Any())))
                    {
                        if (detail.BasicDetail != null)
                        {
                            detail.BasicDetail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                        }

                        employeeDetails.Add(detail);
                    }
                }
            }

            return employeeDetails;
        }

        ///education--
        public async Task<Guid> SaveeducationDetailTempAsync(EmployeeEducationDetailsDto educationDetailDto, string submittedBy)
        {
            if (educationDetailDto == null)
                throw new ArgumentNullException(nameof(educationDetailDto));

            var temp = new EmployeeTempBatch();

            var jsonObj = new { Educationdetail = educationDetailDto };
            temp.SubmittedDataJson = JsonSerializer.Serialize(jsonObj);

            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;
            temp.EmployeeId = educationDetailDto.EmployeeId;

            _context.EmployeeTempBatches.Add(temp);
            await _context.SaveChangesAsync();

            return temp.TempBatchId;
        }


        public async Task<bool> UpdateEducationDetailTempByEmployeeIdAsync( Guid employeeId,EmployeeEducationDetailsDto educationDetailDto,string submittedBy)
        {
            if (educationDetailDto == null)
                throw new ArgumentNullException(nameof(educationDetailDto));

            var temp = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId && t.SubmittedDataJson.Contains("\"Educationdetail\""))
                .FirstOrDefaultAsync();

            if (temp == null)
                return false; 

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var existingData = JsonSerializer.Deserialize<combine>(temp.SubmittedDataJson, options)
                              ?? new combine();

            existingData.Educationdetail = new EmployeeEducationDetailsDto
            {
                EmployeeEducationDetailsId = educationDetailDto.EmployeeEducationDetailsId,
                EmployeeId = educationDetailDto.EmployeeId ?? Guid.Empty,
                EmployeeQualification = educationDetailDto.EmployeeQualification,
                EmployeeYearOfPassing = educationDetailDto.EmployeeYearOfPassing,
                EmployeeBoardOrUniversity = educationDetailDto.EmployeeBoardOrUniversity,
                EmployeePercentageSecured = educationDetailDto.EmployeePercentageSecured,
                EmployeeCgpasecured = educationDetailDto.EmployeeCgpasecured,
                EmployeeCertificateImage = educationDetailDto.EmployeeCertificateImage,
                EmployeeMarksheetImage = educationDetailDto.EmployeeMarksheetImage,
                Status = educationDetailDto.Status
            };

            temp.SubmittedDataJson = JsonSerializer.Serialize(existingData, options);
            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(temp);
            await _context.SaveChangesAsync();

            return true;
        }



        public async Task<List<EmployeeEducationDetailsDto>> GetEmployeeEducationDetailsByIdAsync(Guid employeeId)
        {
            var tempBatches = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId)
                .OrderByDescending(t => t.SubmittedDate)
                .ToListAsync();

            List<EmployeeEducationDetailsDto> employeeDetails = new List<EmployeeEducationDetailsDto>();

            foreach (var batch in tempBatches)
            {
                if (!string.IsNullOrEmpty(batch.SubmittedDataJson))
                {
                    try
                    {
                        if (batch.SubmittedDataJson.TrimStart().StartsWith("["))
                        {
                            var details = JsonSerializer.Deserialize<List<EmployeeEducationDetailsDto>>(batch.SubmittedDataJson);
                            if (details != null)
                            {
                                foreach (var detail in details)
                                {
                                    if (IsValidEducationDetail(detail))
                                    {
                                        detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                        employeeDetails.Add(detail);
                                    }
                                }
                            }
                        }
                        else
                        {
                            using var doc = JsonDocument.Parse(batch.SubmittedDataJson);
                            if (doc.RootElement.TryGetProperty("Educationdetail", out var eduElement))
                            {
                                var detail = eduElement.Deserialize<EmployeeEducationDetailsDto>();
                                if (detail != null && IsValidEducationDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                            else
                            {
                                var detail = JsonSerializer.Deserialize<EmployeeEducationDetailsDto>(batch.SubmittedDataJson);
                                if (detail != null && IsValidEducationDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                    }
                }
            }

            return employeeDetails;
        }
        private bool IsValidEducationDetail(EmployeeEducationDetailsDto detail)
        {
            return !string.IsNullOrEmpty(detail.EmployeeQualification)
                   || detail.EmployeeYearOfPassing.HasValue
                   || !string.IsNullOrEmpty(detail.EmployeeBoardOrUniversity)
                   || detail.EmployeePercentageSecured.HasValue
                   || detail.EmployeeCgpasecured.HasValue
                   || !string.IsNullOrEmpty(detail.EmployeeCertificateImage)
                   || !string.IsNullOrEmpty(detail.EmployeeMarksheetImage);
        }


       // savebank
        public async Task<Guid> SaveBankDetailTempAsync(EmployeeBankDetaelDto bankDetailDto, string submittedBy)
        {
            if (bankDetailDto == null)
                throw new ArgumentNullException(nameof(bankDetailDto));

            var temp = new EmployeeTempBatch();

            var jsonObj = new { Bankdetail = bankDetailDto };
            temp.SubmittedDataJson = JsonSerializer.Serialize(jsonObj);

            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;
            temp.EmployeeId = bankDetailDto.EmployeeId;

            _context.EmployeeTempBatches.Add(temp);
            await _context.SaveChangesAsync();

            return temp.TempBatchId;
        }



        public async Task<bool> UpdateBankDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBankDetaelDto bankDetailDto, string submittedBy)
        {
            if (bankDetailDto == null)
                throw new ArgumentNullException(nameof(bankDetailDto));

            var temp = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId && t.SubmittedDataJson.Contains("\"Bankdetail\""))
                .FirstOrDefaultAsync();

            if (temp == null)
                return false;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var existingData = JsonSerializer.Deserialize<combinebank>(temp.SubmittedDataJson, options)
                              ?? new combinebank();

            existingData.Bankdetail = new EmployeeBankDetaelDto
            {
                Id = bankDetailDto.Id,
                BankMasterId = bankDetailDto.BankMasterId,
                EmployeeId = bankDetailDto.EmployeeId,
                AccountNumber = bankDetailDto.AccountNumber,
                Ifsccode = bankDetailDto.Ifsccode,
                MicrCode = bankDetailDto.MicrCode,
                AccountHolderName = bankDetailDto.AccountHolderName,
                BranchName = bankDetailDto.BranchName,
                BranchAddress = bankDetailDto.BranchAddress,
                Bank = bankDetailDto.Bank,
                AccountType = bankDetailDto.AccountType,
                IBANNumber = bankDetailDto.IBANNumber,
                Status = bankDetailDto.Status,
                PaymentType = bankDetailDto.PaymentType,
                CancelledCheque = bankDetailDto.CancelledCheque
            };


            temp.SubmittedDataJson = JsonSerializer.Serialize(existingData, options);
            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(temp);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<EmployeeBankDetaelDto>> GetEmployeebankDetailsByIdAsync(Guid employeeId)
        {
            var tempBatches = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId)
                .OrderByDescending(t => t.SubmittedDate)
                .ToListAsync();

            List<EmployeeBankDetaelDto> employeeDetails = new List<EmployeeBankDetaelDto>();

            foreach (var batch in tempBatches)
            {
                if (!string.IsNullOrEmpty(batch.SubmittedDataJson))
                {
                    try
                    {
                        if (batch.SubmittedDataJson.TrimStart().StartsWith("["))
                        {
                            var details = JsonSerializer.Deserialize<List<EmployeeBankDetaelDto>>(batch.SubmittedDataJson);
                            if (details != null)
                            {
                                foreach (var detail in details)
                                {
                                    if (IsValidBankDetail(detail))
                                    {
                                        detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                        employeeDetails.Add(detail);
                                    }
                                }
                            }
                        }
                        else
                        {
                            using var doc = JsonDocument.Parse(batch.SubmittedDataJson);
                            if (doc.RootElement.TryGetProperty("Bankdetail", out var bankElement))
                            {
                                var detail = bankElement.Deserialize<EmployeeBankDetaelDto>();
                                if (detail != null && IsValidBankDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                            else
                            {
                                var detail = JsonSerializer.Deserialize<EmployeeBankDetaelDto>(batch.SubmittedDataJson);
                                if (detail != null && IsValidBankDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                    }
                }
            }

            return employeeDetails;
        }
        private bool IsValidBankDetail(EmployeeBankDetaelDto detail)
        {
            return !string.IsNullOrEmpty(detail.AccountNumber)
                   || !string.IsNullOrEmpty(detail.Ifsccode)
                   || !string.IsNullOrEmpty(detail.AccountHolderName)
                   || !string.IsNullOrEmpty(detail.BranchName)
                   || !string.IsNullOrEmpty(detail.AccountType)
                   || !string.IsNullOrEmpty(detail.Status)
                   || !string.IsNullOrEmpty(detail.Bank);
        }

        //statutories
        public async Task<Guid> SaveStatutoriesTempAsync(EmployeeStatutoriesIdentityNoDto StatutoriesDto, string submittedBy)
        {
            if (StatutoriesDto == null)
                throw new ArgumentNullException(nameof(StatutoriesDto));

            var temp = new EmployeeTempBatch();

            var jsonObj = new { Statutorydetail = StatutoriesDto };
            temp.SubmittedDataJson = JsonSerializer.Serialize(jsonObj);

            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;
            temp.EmployeeId = StatutoriesDto.EmployeeId;

            _context.EmployeeTempBatches.Add(temp);
            await _context.SaveChangesAsync();

            return temp.TempBatchId;
        }


        public async Task<bool> UpdateStatutoriesTempByEmployeeIdAsync(Guid employeeId, EmployeeStatutoriesIdentityNoDto statutoriesDetailDto, string submittedBy)
        {
            if (statutoriesDetailDto == null)
                throw new ArgumentNullException(nameof(statutoriesDetailDto));

            var temp = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId && t.SubmittedDataJson.Contains("\"Statutorydetail\""))
                .FirstOrDefaultAsync();

            if (temp == null)
                return false;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var existingData = JsonSerializer.Deserialize<Statuatoriesdto>(temp.SubmittedDataJson, options)
                              ?? new Statuatoriesdto();

            existingData.Statutorydetail = new EmployeeStatutoriesIdentityNoDto
            {
                Id = statutoriesDetailDto.Id,
                EmployeeId = statutoriesDetailDto.EmployeeId,
                EmployeePanno = statutoriesDetailDto.EmployeePanno,
                TDSRegime = statutoriesDetailDto.TDSRegime,
                EmployeePfno = statutoriesDetailDto.EmployeePfno,
                EmployeeUanno = statutoriesDetailDto.EmployeeUanno,
                EmployeeEsino = statutoriesDetailDto.EmployeeEsino,
                Status = statutoriesDetailDto.Status
            };


            temp.SubmittedDataJson = JsonSerializer.Serialize(existingData, options);
            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(temp);
            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<List<EmployeeStatutoriesIdentityNoDto>> GetEmployeeStatutoriesByIdAsync(Guid employeeId)
        {
            var tempBatches = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId)
                .OrderByDescending(t => t.SubmittedDate)
                .ToListAsync();

            List<EmployeeStatutoriesIdentityNoDto> employeeDetails = new List<EmployeeStatutoriesIdentityNoDto>();

            foreach (var batch in tempBatches)
            {
                if (!string.IsNullOrEmpty(batch.SubmittedDataJson))
                {
                    try
                    {
                        if (batch.SubmittedDataJson.TrimStart().StartsWith("["))
                        {
                            var details = JsonSerializer.Deserialize<List<EmployeeStatutoriesIdentityNoDto>>(batch.SubmittedDataJson);
                            if (details != null)
                            {
                                foreach (var detail in details)
                                {
                                    if (IsValidStatutoryDetail(detail))
                                    {
                                        detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                        employeeDetails.Add(detail);
                                    }
                                }
                            }
                        }
                        else
                        {
                            using var doc = JsonDocument.Parse(batch.SubmittedDataJson);
                            if (doc.RootElement.TryGetProperty("Statutorydetail", out var statutoryElement))
                            {
                                var detail = statutoryElement.Deserialize<EmployeeStatutoriesIdentityNoDto>();
                                if (detail != null && IsValidStatutoryDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                            else
                            {
                                var detail = JsonSerializer.Deserialize<EmployeeStatutoriesIdentityNoDto>(batch.SubmittedDataJson);
                                if (detail != null && IsValidStatutoryDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                    }
                }
            }

            return employeeDetails;
        }
        private bool IsValidStatutoryDetail(EmployeeStatutoriesIdentityNoDto detail)
        {
            return !string.IsNullOrEmpty(detail.EmployeePanno)
                   || !string.IsNullOrEmpty(detail.TDSRegime)
                   || !string.IsNullOrEmpty(detail.EmployeePfno)
                   || !string.IsNullOrEmpty(detail.EmployeeUanno)
                   || !string.IsNullOrEmpty(detail.EmployeeEsino);
        }

        //familydetail--
        public async Task<Guid> SaveemployeefamilydetailsTempAsync(EmployeeFamilyDetailsDto familyDto, string submittedBy)
        {
            if (familyDto == null)
                throw new ArgumentNullException(nameof(familyDto));

            var temp = new EmployeeTempBatch();

            var jsonObj = new { familydetail = familyDto };
            temp.SubmittedDataJson = JsonSerializer.Serialize(jsonObj);

            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;
            temp.EmployeeId = familyDto.EmployeeId;

            _context.EmployeeTempBatches.Add(temp);
            await _context.SaveChangesAsync();

            return temp.TempBatchId;
        }
        public async Task<bool> UpdatefamilyTempByEmployeeIdAsync(Guid employeeId, EmployeeFamilyDetailsDto familyDetailDto, string submittedBy)
        {
            if (familyDetailDto == null)
                throw new ArgumentNullException(nameof(familyDetailDto));

            var temp = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId && t.SubmittedDataJson.Contains("\"familydetail\""))
                .FirstOrDefaultAsync();

            if (temp == null)
                return false;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var existingData = JsonSerializer.Deserialize<Familydto>(temp.SubmittedDataJson, options)
                              ?? new Familydto();

            existingData.familydetail = new EmployeeFamilyDetailsDto
            {
                EmployeeFamilyId = familyDetailDto.EmployeeFamilyId,
                MemberName = familyDetailDto.MemberName,
                MemberRelation = familyDetailDto.MemberRelation,
                MemberDob = familyDetailDto.MemberDob,
                EmployeeId = familyDetailDto.EmployeeId,
                Status = familyDetailDto.Status
            };



            temp.SubmittedDataJson = JsonSerializer.Serialize(existingData, options);
            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(temp);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<EmployeeFamilyDetailsDto>> GetEmployeeFamilyDetailsByIdAsync(Guid employeeId)
        {
            var tempBatches = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId)
                .OrderByDescending(t => t.SubmittedDate)
                .ToListAsync();

            List<EmployeeFamilyDetailsDto> employeeDetails = new List<EmployeeFamilyDetailsDto>();

            foreach (var batch in tempBatches)
            {
                if (!string.IsNullOrEmpty(batch.SubmittedDataJson))
                {
                    try
                    {
                        if (batch.SubmittedDataJson.TrimStart().StartsWith("["))
                        {
                            var details = JsonSerializer.Deserialize<List<EmployeeFamilyDetailsDto>>(batch.SubmittedDataJson);
                            if (details != null)
                            {
                                foreach (var detail in details)
                                {
                                    if (IsValidFamilyDetail(detail))
                                    {
                                        detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                        employeeDetails.Add(detail);
                                    }
                                }
                            }
                        }
                        else
                        {
                            using var doc = JsonDocument.Parse(batch.SubmittedDataJson);
                            if (doc.RootElement.TryGetProperty("familydetail", out var famElement))
                            {
                                var detail = famElement.Deserialize<EmployeeFamilyDetailsDto>();
                                if (detail != null && IsValidFamilyDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                            else
                            {
                                var detail = JsonSerializer.Deserialize<EmployeeFamilyDetailsDto>(batch.SubmittedDataJson);
                                if (detail != null && IsValidFamilyDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                    }
                }
            }

            return employeeDetails;
        }
        private bool IsValidFamilyDetail(EmployeeFamilyDetailsDto detail)
        {
            return !string.IsNullOrEmpty(detail.MemberName)
                   || !string.IsNullOrEmpty(detail.MemberRelation)
                   || detail.MemberDob.HasValue;
        }


        //nomineedetails
        public async Task<Guid> SaveemployeenomineedetailsTempAsync(EmployeeNomineesDto nomineeDto, string submittedBy)
        {
            if (nomineeDto == null)
                throw new ArgumentNullException(nameof(nomineeDto));

            var temp = new EmployeeTempBatch();

            var jsonObj = new { Nomineedetail = nomineeDto };
            temp.SubmittedDataJson = JsonSerializer.Serialize(jsonObj);

            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;
            temp.EmployeeId = nomineeDto.EmployeeId;

            _context.EmployeeTempBatches.Add(temp);
            await _context.SaveChangesAsync();

            return temp.TempBatchId;
        }

        public async Task<List<EmployeeNomineesDto>> GetEmployeeNomineesByIdAsync(Guid employeeId)
        {
            var tempBatches = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId)
                .OrderByDescending(t => t.SubmittedDate)
                .ToListAsync();

            List<EmployeeNomineesDto> employeeNominees = new List<EmployeeNomineesDto>();

            foreach (var batch in tempBatches)
            {
                if (!string.IsNullOrEmpty(batch.SubmittedDataJson))
                {
                    try
                    {
                        if (batch.SubmittedDataJson.TrimStart().StartsWith("["))
                        {
                            var nominees = JsonSerializer.Deserialize<List<EmployeeNomineesDto>>(batch.SubmittedDataJson);
                            if (nominees != null)
                            {
                                foreach (var nominee in nominees)
                                {
                                    if (IsValidNomineeDetail(nominee))
                                    {
                                        nominee.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                        employeeNominees.Add(nominee);
                                    }
                                }
                            }
                        }
                        else
                        {
                            using var doc = JsonDocument.Parse(batch.SubmittedDataJson);
                            if (doc.RootElement.TryGetProperty("Nomineedetail", out var nomineeElement))
                            {
                                var nominee = nomineeElement.Deserialize<EmployeeNomineesDto>();
                                if (nominee != null && IsValidNomineeDetail(nominee))
                                {
                                    nominee.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeNominees.Add(nominee);
                                }
                            }
                            else
                            {
                                var nominee = JsonSerializer.Deserialize<EmployeeNomineesDto>(batch.SubmittedDataJson);
                                if (nominee != null && IsValidNomineeDetail(nominee))
                                {
                                    nominee.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeNominees.Add(nominee);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                    }
                }
            }

            return employeeNominees;
        }

        private bool IsValidNomineeDetail(EmployeeNomineesDto nominee)
        {

            return nominee.EmployeeNomineeId != Guid.Empty
                   && nominee.EmployeeNomineeTypeId != Guid.Empty;
            //&& nominee.NomineePercentOfShare > 0;
        }



        //previousemployeement--
        public async Task<Guid> SavePfPreviousEmployeeDetailsTempAsync(PfPreviousEmployeeDetailsDto previousDto, string submittedBy)
        {
            if (previousDto == null)
                throw new ArgumentNullException(nameof(previousDto));

            var temp = new EmployeeTempBatch();

            var jsonObj = new { PreviousEmployeeDetails = previousDto };
            temp.SubmittedDataJson = JsonSerializer.Serialize(jsonObj);

            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;
            temp.EmployeeId = previousDto.EmployeeId;

            _context.EmployeeTempBatches.Add(temp);
            await _context.SaveChangesAsync();

            return temp.TempBatchId;
        }


        public async Task<bool> UpdatepfpreviousTempByEmployeeIdAsync(Guid employeeId, PfPreviousEmployeeDetailsDto previousDto, string submittedBy)
        {
            if (previousDto == null)
                throw new ArgumentNullException(nameof(previousDto));

            var temp = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId && t.SubmittedDataJson.Contains("\"PreviousEmployeeDetails\""))
                .FirstOrDefaultAsync();

            if (temp == null)
                return false;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var existingData = JsonSerializer.Deserialize<PfPreviousEmployeeDetails>(temp.SubmittedDataJson, options)
                              ?? new PfPreviousEmployeeDetails();

            existingData.PreviousEmployeeDetails = new PfPreviousEmployeeDetailsDto
            {
                PfPreviousEmployeeDetailId = previousDto.PfPreviousEmployeeDetailId,
                EmployeeId = previousDto.EmployeeId,
                CompanyName = previousDto.CompanyName,
                UANnumber = previousDto.UANnumber,
                DateOfJoining = previousDto.DateOfJoining,
                DateOfExit = previousDto.DateOfExit,
                IsEPFapplicable = previousDto.IsEPFapplicable,
                TotalWorkingExperience = previousDto.TotalWorkingExperience,
                Status = previousDto.Status
            };

            temp.SubmittedDataJson = JsonSerializer.Serialize(existingData, options);
            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(temp);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<PfPreviousEmployeeDetailsDto>> GetPfPreviousEmployeeDetailsByIdAsync(Guid employeeId)
        {
            var tempBatches = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId)
                .OrderByDescending(t => t.SubmittedDate)
                .ToListAsync();

            List<PfPreviousEmployeeDetailsDto> employeeDetails = new List<PfPreviousEmployeeDetailsDto>();

            foreach (var batch in tempBatches)
            {
                if (!string.IsNullOrEmpty(batch.SubmittedDataJson))
                {
                    try
                    {
                        if (batch.SubmittedDataJson.TrimStart().StartsWith("["))
                        {
                            var details = JsonSerializer.Deserialize<List<PfPreviousEmployeeDetailsDto>>(batch.SubmittedDataJson);
                            if (details != null)
                            {
                                foreach (var detail in details)
                                {
                                    if (IsValidPreviousDetail(detail))
                                    {
                                        detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                        employeeDetails.Add(detail);
                                    }
                                }
                            }
                        }
                        else
                        {
                            using var doc = JsonDocument.Parse(batch.SubmittedDataJson);
                            if (doc.RootElement.TryGetProperty("PreviousEmployeeDetails", out var pfElement))
                            {
                                var detail = pfElement.Deserialize<PfPreviousEmployeeDetailsDto>();
                                if (detail != null && IsValidPreviousDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                            else
                            {
                                var detail = JsonSerializer.Deserialize<PfPreviousEmployeeDetailsDto>(batch.SubmittedDataJson);
                                if (detail != null && IsValidPreviousDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    employeeDetails.Add(detail);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                    }
                }
            }

            return employeeDetails;
        }
        private bool IsValidPreviousDetail(PfPreviousEmployeeDetailsDto detail)
        {
            return !string.IsNullOrEmpty(detail.CompanyName)
                   || !string.IsNullOrEmpty(detail.UANnumber)
                   || detail.DateOfJoining.HasValue
                   || detail.DateOfExit.HasValue
                   || detail.TotalWorkingExperience.HasValue;
        }


        /// medical
        public async Task<Guid> SaveEmployeeMedicalDetailsTempAsync(EmployeeMedicalDetailDto previousDto, string submittedBy)
        {
            if (previousDto == null)
                throw new ArgumentNullException(nameof(previousDto));

            var temp = new EmployeeTempBatch();

            var jsonObj = new { EmployeeMedicalDetails = previousDto };
            temp.SubmittedDataJson = JsonSerializer.Serialize(jsonObj);

            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;
            temp.EmployeeId = previousDto.EmployeeId;

            _context.EmployeeTempBatches.Add(temp);
            await _context.SaveChangesAsync();

            return temp.TempBatchId;
        }

        public async Task<bool> UpdateEmployeeMedicalDetailsByEmployeeIdAsync(Guid employeeId, EmployeeMedicalDetailDto medicaldto, string submittedBy)
        {
            if (medicaldto == null)
                throw new ArgumentNullException(nameof(medicaldto));

            var temp = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId && t.SubmittedDataJson.Contains("\"EmployeeMedicalDetails\""))
                .FirstOrDefaultAsync();

            if (temp == null)
                return false;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var existingData = JsonSerializer.Deserialize<EmployeeMedicalDetail>(temp.SubmittedDataJson, options)
                              ?? new EmployeeMedicalDetail();

            existingData.EmployeeMedicalDetails = new EmployeeMedicalDetailDto
            {
                MedicalId = medicaldto.MedicalId,
                EmployeeId = medicaldto.EmployeeId,
                IsMedicallyFit = medicaldto.IsMedicallyFit,
                PhysicalDisabilities = medicaldto.PhysicalDisabilities,
                KnownAllergies = medicaldto.KnownAllergies,
                CurrentMedications = medicaldto.CurrentMedications,
                MedicalInsuranceProvider = medicaldto.MedicalInsuranceProvider,
                PolicyNumber = medicaldto.PolicyNumber,
                MedicalFitnessCertificate = medicaldto.MedicalFitnessCertificate,
                InsuranceCard = medicaldto.InsuranceCard
            };


            temp.SubmittedDataJson = JsonSerializer.Serialize(existingData, options);
            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(temp);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<EmployeeMedicalDetailDto>> GetEmployeeMedicalDetailsByIdAsync(Guid employeeId)
        {
            var tempBatches = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId)
                .OrderByDescending(t => t.SubmittedDate)
                .ToListAsync();

            List<EmployeeMedicalDetailDto> medicalDetails = new List<EmployeeMedicalDetailDto>();

            foreach (var batch in tempBatches)
            {
                if (!string.IsNullOrEmpty(batch.SubmittedDataJson))
                {
                    try
                    {
                        if (batch.SubmittedDataJson.TrimStart().StartsWith("["))
                        {
                            var details = JsonSerializer.Deserialize<List<EmployeeMedicalDetailDto>>(batch.SubmittedDataJson);
                            if (details != null)
                            {
                                foreach (var detail in details)
                                {
                                    if (IsValidMedicalDetail(detail))
                                    {
                                        detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                        medicalDetails.Add(detail);
                                    }
                                }
                            }
                        }
                        else
                        {
                            using var doc = JsonDocument.Parse(batch.SubmittedDataJson);
                            if (doc.RootElement.TryGetProperty("EmployeeMedicalDetails", out var medElement))

                            {
                                var detail = medElement.Deserialize<EmployeeMedicalDetailDto>();
                                if (detail != null && IsValidMedicalDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    medicalDetails.Add(detail);
                                }
                            }
                            else
                            {

                                var detail = JsonSerializer.Deserialize<EmployeeMedicalDetailDto>(batch.SubmittedDataJson);
                                if (detail != null && IsValidMedicalDetail(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    medicalDetails.Add(detail);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                    }
                }
            }

            return medicalDetails;
        }
        private bool IsValidMedicalDetail(EmployeeMedicalDetailDto detail)
        {
            return detail != null &&
                   detail.IsMedicallyFit ||
                   !string.IsNullOrEmpty(detail.PhysicalDisabilities) ||
                   !string.IsNullOrEmpty(detail.KnownAllergies) ||
                   !string.IsNullOrEmpty(detail.CurrentMedications) ||
                   !string.IsNullOrEmpty(detail.MedicalInsuranceProvider) ||
                   !string.IsNullOrEmpty(detail.PolicyNumber) ||
                   !string.IsNullOrEmpty(detail.MedicalFitnessCertificate) ||
                   !string.IsNullOrEmpty(detail.InsuranceCard);
        }



        //Declarationandaggrement
        public async Task<Guid> SaveEmployeeDecelarationTempAsync(DeclarationAndAgreementDto Dto, string submittedBy)
        {
            if (Dto == null)
                throw new ArgumentNullException(nameof(Dto));

            var temp = new EmployeeTempBatch();

            var jsonObj = new { EmployeAggrementDetails = Dto };
            temp.SubmittedDataJson = JsonSerializer.Serialize(jsonObj);

            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;
            temp.EmployeeId = Dto.EmployeeId;

            _context.EmployeeTempBatches.Add(temp);
            await _context.SaveChangesAsync();

            return temp.TempBatchId;
        }

        public async Task<bool> UpdateEmployeeDecelarationByEmployeeIdAsync(Guid employeeId, DeclarationAndAgreementDto declarationDto, string submittedBy)
        {
            if (declarationDto == null)
                throw new ArgumentNullException(nameof(declarationDto));

            var temp = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId && t.SubmittedDataJson.Contains("\"EmployeAggrementDetails\""))
                .FirstOrDefaultAsync();

            if (temp == null)
                return false;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var existingData = JsonSerializer.Deserialize<DeclarationAndAgreement>(temp.SubmittedDataJson, options)
                              ?? new DeclarationAndAgreement();

            existingData.EmployeAggrementDetails = new DeclarationAndAgreementDto
            {
                AggrementId = declarationDto.AggrementId,
                EmployeeId = declarationDto.EmployeeId,
                AcceptTermsAndConditions = declarationDto.AcceptTermsAndConditions,
                ConsentBackgroundVerification = declarationDto.ConsentBackgroundVerification,
                MaintainConfidentiality = declarationDto.MaintainConfidentiality,
                AbideByCompanyCodeOfConduct = declarationDto.AbideByCompanyCodeOfConduct,
                AuthorizeSalaryDisclosure = declarationDto.AuthorizeSalaryDisclosure,
                SignedOfferLetter = declarationDto.SignedOfferLetter,
                SignedNdaOrConfidentialityAgreement = declarationDto.SignedNdaOrConfidentialityAgreement,
                BackgroundVerificationForm = declarationDto.BackgroundVerificationForm
            };



            temp.SubmittedDataJson = JsonSerializer.Serialize(existingData, options);
            temp.Status = "Pending";
            temp.SubmittedBy = submittedBy;
            temp.SubmittedDate = DateTime.Now;

            _context.EmployeeTempBatches.Update(temp);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<DeclarationAndAgreementDto>> GetDeclarationAndAgreementByIdAsync(Guid employeeId)
        {
            var tempBatches = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId)
                .OrderByDescending(t => t.SubmittedDate)
                .ToListAsync();

            List<DeclarationAndAgreementDto> agreements = new List<DeclarationAndAgreementDto>();

            foreach (var batch in tempBatches)
            {
                if (!string.IsNullOrEmpty(batch.SubmittedDataJson))
                {
                    try
                    {
                        if (batch.SubmittedDataJson.TrimStart().StartsWith("["))
                        {
                            var details = JsonSerializer.Deserialize<List<DeclarationAndAgreementDto>>(batch.SubmittedDataJson);
                            if (details != null)
                            {
                                foreach (var detail in details)
                                {
                                    if (IsValidAgreement(detail))
                                    {
                                        detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                        agreements.Add(detail);
                                    }
                                }
                            }
                        }
                        else
                        {
                            using var doc = JsonDocument.Parse(batch.SubmittedDataJson);
                            if (doc.RootElement.TryGetProperty("EmployeAggrementDetails", out var agrElement))

                            {
                                var detail = agrElement.Deserialize<DeclarationAndAgreementDto>();
                                if (detail != null && IsValidAgreement(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    agreements.Add(detail);
                                }
                            }
                            else
                            {
                                var detail = JsonSerializer.Deserialize<DeclarationAndAgreementDto>(batch.SubmittedDataJson);
                                if (detail != null && IsValidAgreement(detail))
                                {
                                    detail.EmployeeId = batch.EmployeeId ?? Guid.Empty;
                                    agreements.Add(detail);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                    }
                }
            }

            return agreements;
        }

        private bool IsValidAgreement(DeclarationAndAgreementDto detail)
        {
            return detail != null &&
                   (detail.AcceptTermsAndConditions == true ||
                    detail.ConsentBackgroundVerification == true ||
                    detail.MaintainConfidentiality == true ||
                    detail.AbideByCompanyCodeOfConduct == true ||
                    detail.AuthorizeSalaryDisclosure == true ||
                    !string.IsNullOrEmpty(detail.SignedOfferLetter) ||
                    !string.IsNullOrEmpty(detail.SignedNdaOrConfidentialityAgreement) ||
                    !string.IsNullOrEmpty(detail.BackgroundVerificationForm));
        }


        ///Approvel--
        public async Task ApproveEmployeeDataAsync(Guid employeeId, string approvedBy)
        {
            var pendingBatches = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == employeeId && t.Status == "Pending")
                .ToListAsync();

            if (!pendingBatches.Any())
                throw new Exception("No pending batches found for this employee");

            foreach (var temp in pendingBatches)
            {
                using var doc = JsonDocument.Parse(temp.SubmittedDataJson);

                //////basicdetail--------

                if (doc.RootElement.TryGetProperty("BasicDetail", out var basicDetailJson))
                {
                    var basicDto = JsonSerializer.Deserialize<EmployeeBasicdetaildto>(basicDetailJson.GetRawText());
                    if (basicDto != null)
                    {
                        if (basicDto.DesignationId == Guid.Empty ||
                            basicDto.DepartmentId == Guid.Empty ||
                            basicDto.CompanyId == Guid.Empty ||
                            basicDto.CompanyBranchId == Guid.Empty)
                        {
                            throw new Exception("Designation, Department, Company and Branch must be filled by HR at approval.");
                        }

                        var existing = await _context.EmployeeBasicDetails
                            .FirstOrDefaultAsync(e => e.EmployeeId == basicDto.EmployeeId);

                        if (existing != null)
                        {
                            existing.EmployeeCode = basicDto.EmployeeCode;
                            existing.GroupLeader = basicDto.Group;
                            existing.EmployeeFirstName = basicDto.EmployeeFirstName;
                            existing.EmployeeMiddleName = basicDto.EmployeeMiddleName;
                            existing.EmployeeLastName = basicDto.EmployeeLastName;
                            existing.DateOfJoining = basicDto.DateOfJoining;
                            existing.DateOfExit = basicDto.DateOfExit;
                            existing.Status = 1;
                            existing.DesignationId = basicDto.DesignationId;
                            existing.DepartmentId = basicDto.DepartmentId;
                            existing.CompanyId = basicDto.CompanyId;
                            existing.CompanyBranchId = basicDto.CompanyBranchId;
                            existing.MinimumWagesCategoryId = basicDto.MinimumWagesCategoryId;
                            existing.ModifiedDate = DateTime.Now;
                            existing.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var entity = new EmployeeBasicDetail
                            {
                                EmployeeId = basicDto.EmployeeId != Guid.Empty ? basicDto.EmployeeId : Guid.NewGuid(),
                                EmployeeCode = basicDto.EmployeeCode,
                                GroupLeader = basicDto.Group,
                                EmployeeFirstName = basicDto.EmployeeFirstName,
                                EmployeeMiddleName = basicDto.EmployeeMiddleName,
                                EmployeeLastName = basicDto.EmployeeLastName,
                                DateOfJoining = basicDto.DateOfJoining,
                                DateOfExit = basicDto.DateOfExit,
                                Status = 1,
                                DesignationId = basicDto.DesignationId,
                                DepartmentId = basicDto.DepartmentId,
                                CompanyId = basicDto.CompanyId,
                                CompanyBranchId = basicDto.CompanyBranchId,
                                MinimumWagesCategoryId = basicDto.MinimumWagesCategoryId,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy,
                                PayCode = "",
                                PostedInCity = null
                            };
                            _context.EmployeeBasicDetails.Add(entity);
                        }
                    }
                }

                ///personadetail-------
                if (doc.RootElement.TryGetProperty("PersonalDetail", out var personalDetailJson))
                {
                    var personalDto = JsonSerializer.Deserialize<EmployeePersonalDetailsDto>(personalDetailJson.GetRawText());
                    if (personalDto != null)
                    {
                        var existingPersonal = await _context.EmployeePersonalDetails
                            .FirstOrDefaultAsync(p => p.EmployeePersonalDetailsId == personalDto.EmployeePersonalDetailsId);

                        if (existingPersonal != null)
                        {
                            existingPersonal.EmployeeId = personalDto.EmployeeId;
                            existingPersonal.EmployeeDob = personalDto.EmployeeDob;
                            existingPersonal.GenderId = personalDto.GenderId;
                            existingPersonal.MaritalStatus = personalDto.MaritalStatus;
                            existingPersonal.Status = personalDto.Status;
                            existingPersonal.EmployeeNationality = personalDto.EmployeeNationality;
                            existingPersonal.EmployeeBloodGroup = personalDto.EmployeeBloodGroup;
                            existingPersonal.EmployeePhoto = personalDto.EmployeePhoto;
                            existingPersonal.ModifiedDate = DateTime.Now;
                            existingPersonal.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var personalEntity = new EmployeePersonalDetail
                            {
                                EmployeePersonalDetailsId = personalDto.EmployeePersonalDetailsId != Guid.Empty ? personalDto.EmployeePersonalDetailsId : Guid.NewGuid(),
                                EmployeeId = personalDto.EmployeeId,
                                EmployeeDob = personalDto.EmployeeDob,
                                GenderId = personalDto.GenderId,
                                MaritalStatus = personalDto.MaritalStatus,
                                Status = personalDto.Status,
                                EmployeeNationality = personalDto.EmployeeNationality,
                                EmployeeBloodGroup = personalDto.EmployeeBloodGroup,
                                EmployeePhoto = personalDto.EmployeePhoto,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy
                            };
                            _context.EmployeePersonalDetails.Add(personalEntity);
                        }
                    }
                }

                //Addressdetail-----------
                if (doc.RootElement.TryGetProperty("addressDetailRequests", out var addressDetailJson))
                {
                    var personalDtos = JsonSerializer.Deserialize<List<AddressDetailRequestsDto>>(addressDetailJson.GetRawText());

                    if (personalDtos != null && personalDtos.Count > 0)
                    {
                        foreach (var personalDto in personalDtos)
                        {
                            var existingPersonal = await _context.AddressDetails
                                .FirstOrDefaultAsync(p => p.Id == personalDto.Id);

                            if (existingPersonal != null)
                            {
                                existingPersonal.EmployeeId = personalDto.EmployeeId;
                                existingPersonal.AddressType = personalDto.AddressType;
                                existingPersonal.AddressLine = personalDto.AddressLine;
                                existingPersonal.PinCode = personalDto.PinCode;
                                existingPersonal.Status = personalDto.Status;
                                existingPersonal.CountryId = personalDto.CountryId;
                                existingPersonal.StateId = personalDto.StateId;
                                existingPersonal.CityId = personalDto.CityId;
                                existingPersonal.ModifiedDate = DateTime.Now;
                                existingPersonal.ModifiedBy = approvedBy;
                            }
                            else
                            {
                                var personalEntity = new AddressDetail
                                {
                                    Id = personalDto.Id != Guid.Empty ? personalDto.Id : Guid.NewGuid(),
                                    EmployeeId = personalDto.EmployeeId,
                                    AddressType = personalDto.AddressType,
                                    AddressLine = personalDto.AddressLine,
                                    PinCode = personalDto.PinCode,
                                    Status = personalDto.Status,
                                    CountryId = personalDto.CountryId,
                                    CityId = personalDto.CityId,
                                    StateId = personalDto.StateId,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = approvedBy
                                };

                                _context.AddressDetails.Add(personalEntity);
                            }
                        }
                    }
                }

                //Employeecontact---------

                if (doc.RootElement.TryGetProperty("contactDetails", out var contactDetailJson))
                {
                    var personalDto = JsonSerializer.Deserialize<EmployeeContactDetailsDto>(contactDetailJson.GetRawText());
                    if (personalDto != null)
                    {
                        var existingPersonal = await _context.EmployeeContactDetails
                            .FirstOrDefaultAsync(p => p.EmployeeContactDetailsId == personalDto.EmployeeContactDetailsId);

                        if (existingPersonal != null)
                        {
                            existingPersonal.EmployeeId = personalDto.EmployeeId;
                            existingPersonal.Email = personalDto.Email;
                            existingPersonal.PersonalEmailId = personalDto.PersonalEmailId;
                            existingPersonal.PrimaryMobileNo = personalDto.PrimaryMobileNo;
                            existingPersonal.Status = personalDto.Status;
                            existingPersonal.SecondaryMobileNo = personalDto.SecondaryMobileNo;
                            existingPersonal.WorkPhoneNo = personalDto.WorkPhoneNo;
                            existingPersonal.FloorNumber = personalDto.FloorNumber;
                            existingPersonal.SeatingType = personalDto.SeatingType;
                            existingPersonal.ExtensionNo = personalDto.ExtensionNo;
                            existingPersonal.Remark = personalDto.Remark;
                            existingPersonal.ModifiedDate = DateTime.Now;
                            existingPersonal.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var personalEntity = new EmployeeContactDetail
                            {
                                EmployeeContactDetailsId = personalDto.EmployeeContactDetailsId != Guid.Empty ? personalDto.EmployeeContactDetailsId : Guid.NewGuid(),
                                EmployeeId = personalDto.EmployeeId,
                                Email = personalDto.Email,
                                PersonalEmailId = personalDto.PersonalEmailId,
                                PrimaryMobileNo = personalDto.PrimaryMobileNo,
                                Status = personalDto.Status,
                                SecondaryMobileNo = personalDto.SecondaryMobileNo,
                                WorkPhoneNo = personalDto.WorkPhoneNo,
                                FloorNumber = personalDto.FloorNumber,
                                SeatingType = personalDto.SeatingType,
                                ExtensionNo = personalDto.ExtensionNo,
                                Remark = personalDto.Remark,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy
                            };
                            _context.EmployeeContactDetails.Add(personalEntity);
                        }
                    }
                }

                ///educationdetails
                if (doc.RootElement.TryGetProperty("Educationdetail", out var EducationdetailJson))
                {
                    var personalDto = JsonSerializer.Deserialize<EmployeeEducationDetailsDto>(EducationdetailJson.GetRawText());
                    if (personalDto != null)
                    {
                        var existingPersonal = await _context.EmployeeEducationDetails
                            .FirstOrDefaultAsync(p => p.EmployeeEducationDetailsId == personalDto.EmployeeEducationDetailsId);

                        if (existingPersonal != null)
                        {
                            existingPersonal.EmployeeId = personalDto.EmployeeId;
                            existingPersonal.EmployeeQualification = personalDto.EmployeeQualification;
                            existingPersonal.EmployeeYearOfPassing = personalDto.EmployeeYearOfPassing;
                            existingPersonal.EmployeeBoardOrUniversity = personalDto.EmployeeBoardOrUniversity;
                            existingPersonal.EmployeePercentageSecured = personalDto.EmployeePercentageSecured;
                            existingPersonal.EmployeeCgpasecured = personalDto.EmployeeCgpasecured;
                            existingPersonal.EmployeeCertificateImage = personalDto.EmployeeCertificateImage;
                            existingPersonal.EmployeeMarksheetImage = personalDto.EmployeeMarksheetImage;
                            existingPersonal.Status = personalDto.Status;
                            existingPersonal.ModifiedDate = DateTime.Now;
                            existingPersonal.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var personalEntity = new EmployeeEducationDetail
                            {
                                EmployeeEducationDetailsId = personalDto.EmployeeEducationDetailsId != Guid.Empty ? personalDto.EmployeeEducationDetailsId : Guid.NewGuid(),
                                EmployeeId = personalDto.EmployeeId,
                                EmployeeQualification = personalDto.EmployeeQualification,
                                EmployeeYearOfPassing = personalDto.EmployeeYearOfPassing,
                                EmployeeBoardOrUniversity = personalDto.EmployeeBoardOrUniversity,
                                EmployeePercentageSecured = personalDto.EmployeePercentageSecured,
                                EmployeeCgpasecured = personalDto.EmployeeCgpasecured,
                                EmployeeCertificateImage = personalDto.EmployeeCertificateImage,
                                EmployeeMarksheetImage = personalDto.EmployeeMarksheetImage,
                                Status = personalDto.Status,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy
                            };
                            _context.EmployeeEducationDetails.Add(personalEntity);
                        }
                    }
                }


                ///identity--

                if (doc.RootElement.TryGetProperty("IdentificationProofs", out var identificationDetailJson))
                {
                    var identificationList = JsonSerializer.Deserialize<List<EmployeeIdentificationProofsDto>>(identificationDetailJson.GetRawText());

                    if (identificationList != null && identificationList.Any())
                    {
                        var incomingProofs = identificationList
                            .SelectMany(dto => dto.ProofFiles.Select(f => new
                            {
                                dto.EmployeeId,
                                dto.EmployeeIdentificationType,
                                IdentificationNo = f.EmployeeIdentificationNo,
                                ProofImage = f.EmployeeIdentificationProofImages,
                                Status = dto.Status
                            }))
                            .ToList();

                        var employeeIds = incomingProofs.Select(p => p.EmployeeId).Distinct().ToList();
                        var existingProofs = await _context.EmployeeIdentificationProofs
                            .Where(p => employeeIds.Contains(p.EmployeeId))
                            .ToListAsync();

                        foreach (var proof in incomingProofs)
                        {
                            var existing = existingProofs.FirstOrDefault(p =>
                                p.EmployeeId == proof.EmployeeId &&
                                p.EmployeeIdentificationType == proof.EmployeeIdentificationType &&
                                p.EmployeeIdentificationNo == proof.IdentificationNo);

                            if (existing != null)
                            {
                                existing.EmployeeIdentificationProofImage = proof.ProofImage;
                                existing.Status = proof.Status;
                                existing.ModifiedDate = DateTime.Now;
                                existing.ModifiedBy = approvedBy;
                            }
                            else
                            {
                                var newEntity = new EmployeeIdentificationProof
                                {
                                    EmployeeIdentificationProofId = Guid.NewGuid(),
                                    EmployeeId = proof.EmployeeId,
                                    EmployeeIdentificationType = proof.EmployeeIdentificationType,
                                    EmployeeIdentificationNo = proof.IdentificationNo,
                                    EmployeeIdentificationProofImage = proof.ProofImage,
                                    Status = proof.Status,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = approvedBy
                                };
                                _context.EmployeeIdentificationProofs.Add(newEntity);
                            }
                        }

                        await _context.SaveChangesAsync();
                    }
                }

                ////bankdetail--
                if (doc.RootElement.TryGetProperty("Bankdetail", out var bankDetailJson))
                {
                    var bankDto = JsonSerializer.Deserialize<EmployeeBankDetaelDto>(bankDetailJson.GetRawText());
                    if (bankDto != null)
                    {
                        var existingBank = await _context.EmployeeBankDetails
                            .FirstOrDefaultAsync(b => b.Id == bankDto.Id);

                        if (existingBank != null)
                        {
                            existingBank.AccountNumber = bankDto.AccountNumber;
                            existingBank.Ifsccode = bankDto.Ifsccode;
                            existingBank.MicrCode = bankDto.MicrCode;
                            existingBank.AccountHolderName = bankDto.AccountHolderName;
                            existingBank.BranchName = bankDto.BranchName;
                            existingBank.BranchAddress = bankDto.BranchAddress;
                            existingBank.Bank = bankDto.Bank;
                            existingBank.AccountType = bankDto.AccountType;
                            existingBank.IBANNumber = bankDto.IBANNumber;
                            existingBank.Status = bankDto.Status;
                            existingBank.PaymentType = bankDto.PaymentType;
                            existingBank.CancelledCheque = bankDto.CancelledCheque;
                            existingBank.ModifiedDate = DateTime.Now;
                            existingBank.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var bankEntity = new EmployeeBankDetail
                            {
                                Id = bankDto.Id != Guid.Empty ? bankDto.Id : Guid.NewGuid(),
                                EmployeeId = bankDto.EmployeeId,
                                BankMasterId = bankDto.BankMasterId,
                                AccountNumber = bankDto.AccountNumber,
                                Ifsccode = bankDto.Ifsccode,
                                MicrCode = bankDto.MicrCode,
                                AccountHolderName = bankDto.AccountHolderName,
                                BranchName = bankDto.BranchName,
                                BranchAddress = bankDto.BranchAddress,
                                Bank = bankDto.Bank,
                                AccountType = bankDto.AccountType,
                                IBANNumber = bankDto.IBANNumber,
                                Status = bankDto.Status,
                                PaymentType = bankDto.PaymentType,
                                CancelledCheque = bankDto.CancelledCheque,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy
                            };
                            _context.EmployeeBankDetails.Add(bankEntity);
                        }
                    }
                }

                //stautory--
                if (doc.RootElement.TryGetProperty("Statutorydetail", out var StatutorydetailJson))
                {
                    var bankDto = JsonSerializer.Deserialize<EmployeeStatutoriesIdentityNoDto>(StatutorydetailJson.GetRawText());
                    if (bankDto != null)
                    {
                        var existingBank = await _context.EmployeeStatutoryIdentityNos
                            .FirstOrDefaultAsync(b => b.Id == bankDto.Id);



                        if (existingBank != null)
                        {
                            existingBank.EmployeeId = bankDto.EmployeeId;
                            existingBank.EmployeePanno = bankDto.EmployeePanno;
                            existingBank.TDSRegime = bankDto.TDSRegime;
                            existingBank.EmployeePfno = bankDto.EmployeePfno;
                            existingBank.EmployeeUanno = bankDto.EmployeeUanno;
                            existingBank.EmployeeEsino = bankDto.EmployeeEsino;
                            existingBank.Status = bankDto.Status;
                            existingBank.ModifiedDate = DateTime.Now;
                            existingBank.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var bankEntity = new EmployeeStatutoryIdentityNo
                            {
                                Id = bankDto.Id != Guid.Empty ? bankDto.Id : Guid.NewGuid(),
                                EmployeeId = bankDto.EmployeeId,
                                EmployeePanno = bankDto.EmployeePanno,
                                TDSRegime = bankDto.TDSRegime,
                                EmployeePfno = bankDto.EmployeePfno,
                                EmployeeUanno = bankDto.EmployeeUanno,
                                EmployeeEsino = bankDto.EmployeeEsino,
                                Status = bankDto.Status,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy
                            };
                            _context.EmployeeStatutoryIdentityNos.Add(bankEntity);
                        }
                    }
                }




                if (doc.RootElement.TryGetProperty("employeeFamilyDetailsDto", out var familyDetailJson))
                {
                    List<EmployeeFamilyDetailsDto> familyList = new();

                    if (familyDetailJson.ValueKind == JsonValueKind.Object)
                    {
                        var singleFamily = JsonSerializer.Deserialize<EmployeeFamilyDetailsDto>(familyDetailJson.GetRawText());
                        if (singleFamily != null)
                        {
                            familyList.Add(singleFamily);
                        }
                    }
                    else if (familyDetailJson.ValueKind == JsonValueKind.Array)
                    {
                        familyList = JsonSerializer.Deserialize<List<EmployeeFamilyDetailsDto>>(familyDetailJson.GetRawText());
                    }

                    if (familyList != null && familyList.Any())
                    {
                        foreach (var familyDto in familyList)
                        {
                            var existingFamily = await _context.EmployeeFamilyDetails
                                .FirstOrDefaultAsync(f => f.EmployeeFamilyId == familyDto.EmployeeFamilyId);

                            if (existingFamily != null)
                            {
                                existingFamily.MemberName = familyDto.MemberName;
                                existingFamily.MemberRelation = familyDto.MemberRelation;
                                existingFamily.MemberDob = familyDto.MemberDob;
                                existingFamily.Status = familyDto.Status;
                                existingFamily.ModifiedDate = DateTime.Now;
                                existingFamily.ModifiedBy = approvedBy;
                            }
                            else
                            {
                                var familyEntity = new EmployeeFamilyDetail
                                {
                                    EmployeeFamilyId = familyDto.EmployeeFamilyId != Guid.Empty
                                        ? familyDto.EmployeeFamilyId
                                        : Guid.NewGuid(),
                                    EmployeeId = familyDto.EmployeeId,
                                    MemberName = familyDto.MemberName,
                                    MemberRelation = familyDto.MemberRelation,
                                    MemberDob = familyDto.MemberDob,
                                    Status = familyDto.Status,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = approvedBy
                                };
                                _context.EmployeeFamilyDetails.Add(familyEntity);
                            }
                        }

                        await _context.SaveChangesAsync();
                    }
                }


                //nomineedetail
                //if (doc.RootElement.TryGetProperty("Nomineedetail", out var nomineedetailJson))
                //{
                //    var nomineeDto = JsonSerializer.Deserialize<EmployeeNomineesDto>(nomineedetailJson.GetRawText());
                //    if (nomineeDto != null)
                //    {
                //        var existingNominee = await _context.EmployeeNominees
                //            .FirstOrDefaultAsync(n => n.EmployeeNomineeId == nomineeDto.EmployeeNomineeId);

                //        if (existingNominee != null)
                //        {
                //            existingNominee.EmployeeId = nomineeDto.EmployeeId;
                //            existingNominee.EmployeeFamilyId = nomineeDto.EmployeeFamilyId;
                //            existingNominee.EmployeeNomineeTypeId = nomineeDto.EmployeeNomineeTypeId;
                //            existingNominee.NomineePercentOfShare = nomineeDto.NomineePercentOfShare;
                //            existingNominee.ModifiedDate = DateTime.Now;
                //            existingNominee.ModifiedBy = approvedBy;
                //        }
                //        else
                //        {
                //            var nomineeEntity = new EmployeeNominee
                //            {
                //                EmployeeNomineeId = nomineeDto.EmployeeNomineeId != Guid.Empty
                //                                        ? nomineeDto.EmployeeNomineeId
                //                                        : Guid.NewGuid(),
                //                EmployeeId = nomineeDto.EmployeeId,
                //                EmployeeFamilyId = nomineeDto.EmployeeFamilyId,
                //                EmployeeNomineeTypeId = nomineeDto.EmployeeNomineeTypeId,
                //                NomineePercentOfShare = nomineeDto.NomineePercentOfShare,
                //                CreatedDate = DateTime.Now,
                //                CreatedBy = approvedBy
                //            };

                //            _context.EmployeeNominees.Add(nomineeEntity);
                //        }
                //    }
                //}



                //pfpreviousdetails

                if (doc.RootElement.TryGetProperty("PreviousEmployeeDetails", out var PreviousEmployeeDetailsJson))
                {
                    var pfDto = JsonSerializer.Deserialize<PfPreviousEmployeeDetailsDto>(PreviousEmployeeDetailsJson.GetRawText());
                    if (pfDto != null)
                    {
                        var existingBank = await _context.PfPreviousEmployeeDetails
                            .FirstOrDefaultAsync(b => b.PfPreviousEmployeeDetailId == pfDto.PfPreviousEmployeeDetailId);

                        if (existingBank != null)
                        {
                            existingBank.CompanyName = pfDto.CompanyName;
                            existingBank.UANnumber = pfDto.UANnumber;
                            existingBank.DateOfJoining = pfDto.DateOfJoining;
                            existingBank.DateOfExit = pfDto.DateOfExit;
                            existingBank.IsEPFapplicable = pfDto.IsEPFapplicable;
                            existingBank.Status = pfDto.Status;
                            existingBank.ModifiedDate = DateTime.Now;
                            existingBank.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var bankEntity = new PfPreviousEmployeeDetail
                            {
                                PfPreviousEmployeeDetailId = pfDto.PfPreviousEmployeeDetailId != Guid.Empty ? pfDto.PfPreviousEmployeeDetailId : Guid.NewGuid(),
                                EmployeeId = pfDto.EmployeeId,
                                CompanyName = pfDto.CompanyName,
                                UANnumber = pfDto.UANnumber,
                                DateOfJoining = pfDto.DateOfJoining,
                                DateOfExit = pfDto.DateOfExit,
                                IsEPFapplicable = pfDto.IsEPFapplicable,
                                TotalWorkingExperience = pfDto.TotalWorkingExperience,
                                Status = pfDto.Status,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy
                            };
                            _context.PfPreviousEmployeeDetails.Add(bankEntity);
                        }

                    }
                }

                //employeefamilycontact


                temp.Status = "Approved";
                temp.ApprovedBy = approvedBy;
                temp.ApprovedDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();
        }



        public async Task ApproveEmployeeFamilyContacts(Guid employeeFamilyId, string? approvedBy)
        {
            var family = await _context.EmployeeFamilyDetails
                .FirstOrDefaultAsync(f => f.EmployeeFamilyId == employeeFamilyId);

            if (family == null)
                throw new Exception($"FamilyId {employeeFamilyId} not found in EmployeeFamilyDetails.");

            var employeeId = family.EmployeeId;

            var tempBatch = await _context.EmployeeTempBatches
                .FirstOrDefaultAsync(tb => tb.EmployeeId == employeeId && tb.Status == "Approved");

            if (tempBatch == null)
                throw new Exception($"No temp batch found for EmployeeId {employeeId}");

            using var doc = JsonDocument.Parse(tempBatch.SubmittedDataJson);

            if (!doc.RootElement.TryGetProperty("contactfamilydto", out var contactsJson))
                throw new Exception($"contactfamilydto section not found in JSON for EmployeeId {employeeId}");

            var contacts = JsonSerializer.Deserialize<List<EmployeeContactDetaalFamilyDto>>(contactsJson.GetRawText());

            var familyContacts = contacts
                ?.Where(c => c.EmployeeFamilyId == employeeFamilyId)
                .ToList();

            if (familyContacts == null || !familyContacts.Any())
                throw new Exception($"No contactfamilydto found in temp batch JSON for EmployeeFamilyId {employeeFamilyId}");

            foreach (var contactDto in familyContacts)
            {
                var existingContact = await _context.EmployeeFamilyContactDetails
                    .FirstOrDefaultAsync(c => c.Id == contactDto.Id);

                if (existingContact != null)
                {
                    existingContact.WorkEmailId = contactDto.WorkEmailId;
                    existingContact.PersonalEmailId = contactDto.PersonalEmailId;
                    existingContact.PrimaryMobileNo = contactDto.PrimaryMobileNo;
                    existingContact.SecondaryMobileNo = contactDto.SecondaryMobileNo;
                    existingContact.WorkPhoneNo = contactDto.WorkPhoneNo;
                    existingContact.EmergencyContactNumber = contactDto.EmergencyContactNumber;
                    existingContact.Remark = contactDto.Remark;
                    existingContact.Status = contactDto.Status;
                    existingContact.ModifiedDate = DateTime.Now;
                    existingContact.ModifiedBy = approvedBy;
                }
                else
                {
                    var newContact = new EmployeeContactDetailsFamily
                    {
                        Id = contactDto.Id != Guid.Empty ? contactDto.Id : Guid.NewGuid(),
                        EmployeeFamilyId = employeeFamilyId,
                        WorkEmailId = contactDto.WorkEmailId,
                        PersonalEmailId = contactDto.PersonalEmailId,
                        PrimaryMobileNo = contactDto.PrimaryMobileNo,
                        SecondaryMobileNo = contactDto.SecondaryMobileNo,
                        WorkPhoneNo = contactDto.WorkPhoneNo,
                        EmergencyContactNumber = contactDto.EmergencyContactNumber,
                        Remark = contactDto.Remark,
                        Status = contactDto.Status,
                        CreatedDate = DateTime.Now,
                        CreatedBy = approvedBy
                    };

                    _context.EmployeeFamilyContactDetails.Add(newContact);
                }
            }

            tempBatch.Status = "Approved";
            tempBatch.ApprovedBy = approvedBy;
            tempBatch.ApprovedDate = DateTime.Now;

            await _context.SaveChangesAsync();
        }



        public async Task ApproveEmployeepersonalDataAsync(ApproveEmployeeRequestDto request, string approvedBy)
        {
            var pendingBatches = await _context.EmployeeTempBatches
               .Where(t => t.EmployeeId == request.EmployeeId && t.Status == "Pending")
               .ToListAsync();

            if (!pendingBatches.Any())
                throw new Exception("No pending batches found for this employee");

            foreach (var temp in pendingBatches)
            {
                using var doc = JsonDocument.Parse(temp.SubmittedDataJson);

                //////basicdetail--------

                if (doc.RootElement.TryGetProperty("BasicDetail", out var basicDetailJson))
                {
                    var basicDto = JsonSerializer.Deserialize<EmployeeBasicdetaildto>(basicDetailJson.GetRawText());
                    if (basicDto != null)
                    {
                        basicDto.DesignationId = request.DesignationId;
                        basicDto.DepartmentId = request.DepartmentId;
                        basicDto.CompanyId = request.CompanyId;
                        basicDto.CompanyBranchId = request.CompanyBranchId;
                        basicDto.MinimumWagesCategoryId = request.MinimumWagesCategoryId;

                        if (basicDto.DesignationId == Guid.Empty ||
                            basicDto.DepartmentId == Guid.Empty ||
                            basicDto.CompanyId == Guid.Empty ||
                            basicDto.CompanyBranchId == Guid.Empty ||
                            basicDto.MinimumWagesCategoryId == Guid.Empty)
                        {
                            throw new Exception("Designation, Department, Company and Branch must be filled by HR at approval.");
                        }



                        var existing = await _context.EmployeeBasicDetails
                            .FirstOrDefaultAsync(e => e.EmployeeId == basicDto.EmployeeId);

                        if (existing != null)
                        {
                            existing.EmployeeCode = basicDto.EmployeeCode;
                            existing.GroupLeader = basicDto.Group;
                            existing.EmployeeFirstName = basicDto.EmployeeFirstName;
                            existing.EmployeeMiddleName = basicDto.EmployeeMiddleName;
                            existing.EmployeeLastName = basicDto.EmployeeLastName;
                            existing.DateOfJoining = basicDto.DateOfJoining;
                            existing.DateOfExit = basicDto.DateOfExit;
                            existing.Status = 1;
                            existing.DesignationId = basicDto.DesignationId;
                            existing.DepartmentId = basicDto.DepartmentId;
                            existing.CompanyId = basicDto.CompanyId;
                            existing.CompanyBranchId = basicDto.CompanyBranchId;
                            existing.MinimumWagesCategoryId = basicDto.MinimumWagesCategoryId;
                            existing.ModifiedDate = DateTime.Now;
                            existing.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var entity = new EmployeeBasicDetail
                            {
                                EmployeeId = basicDto.EmployeeId != Guid.Empty ? basicDto.EmployeeId : Guid.NewGuid(),
                                EmployeeCode = basicDto.EmployeeCode,
                                GroupLeader = basicDto.Group,
                                EmployeeFirstName = basicDto.EmployeeFirstName,
                                EmployeeMiddleName = basicDto.EmployeeMiddleName,
                                EmployeeLastName = basicDto.EmployeeLastName,
                                DateOfJoining = basicDto.DateOfJoining,
                                DateOfExit = basicDto.DateOfExit,
                                Status = 1,
                                DesignationId = basicDto.DesignationId,
                                DepartmentId = basicDto.DepartmentId,
                                CompanyId = basicDto.CompanyId,
                                CompanyBranchId = basicDto.CompanyBranchId,
                                MinimumWagesCategoryId = basicDto.MinimumWagesCategoryId,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy,
                                PayCode = "",
                                PostedInCity = null
                            };
                            _context.EmployeeBasicDetails.Add(entity);
                        }
                    }
                }

                ///personaldetail-------
                if (doc.RootElement.TryGetProperty("PersonalDetail", out var personalDetailJson))
                {
                    var personalDto = JsonSerializer.Deserialize<EmployeePersonalDetailsDto>(personalDetailJson.GetRawText());
                    if (personalDto != null)
                    {
                        var existingPersonal = await _context.EmployeePersonalDetails
                            .FirstOrDefaultAsync(p => p.EmployeePersonalDetailsId == personalDto.EmployeePersonalDetailsId);

                        if (existingPersonal != null)
                        {
                            existingPersonal.EmployeeId = personalDto.EmployeeId;
                            existingPersonal.EmployeeDob = personalDto.EmployeeDob;
                            existingPersonal.GenderId = personalDto.GenderId;
                            existingPersonal.MaritalStatus = personalDto.MaritalStatus;
                            existingPersonal.Status = personalDto.Status;
                            existingPersonal.EmployeeNationality = personalDto.EmployeeNationality;
                            existingPersonal.EmployeeBloodGroup = personalDto.EmployeeBloodGroup;
                            existingPersonal.EmployeePhoto = personalDto.EmployeePhoto;
                            existingPersonal.ModifiedDate = DateTime.Now;
                            existingPersonal.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var personalEntity = new EmployeePersonalDetail
                            {
                                EmployeePersonalDetailsId = personalDto.EmployeePersonalDetailsId != Guid.Empty ? personalDto.EmployeePersonalDetailsId : Guid.NewGuid(),
                                EmployeeId = personalDto.EmployeeId,
                                EmployeeDob = personalDto.EmployeeDob,
                                GenderId = personalDto.GenderId,
                                MaritalStatus = personalDto.MaritalStatus,
                                Status = personalDto.Status,
                                EmployeeNationality = personalDto.EmployeeNationality,
                                EmployeeBloodGroup = personalDto.EmployeeBloodGroup,
                                EmployeePhoto = personalDto.EmployeePhoto,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy
                            };
                            _context.EmployeePersonalDetails.Add(personalEntity);
                        }
                    }
                }

                ///educationdetails
                if (doc.RootElement.TryGetProperty("Educationdetail", out var EducationdetailJson))
                {
                    var personalDto = JsonSerializer.Deserialize<EmployeeEducationDetailsDto>(EducationdetailJson.GetRawText());
                    if (personalDto != null)
                    {
                        var existingPersonal = await _context.EmployeeEducationDetails
                            .FirstOrDefaultAsync(p => p.EmployeeEducationDetailsId == personalDto.EmployeeEducationDetailsId);

                        if (existingPersonal != null)
                        {
                            existingPersonal.EmployeeId = personalDto.EmployeeId;
                            existingPersonal.EmployeeQualification = personalDto.EmployeeQualification;
                            existingPersonal.EmployeeYearOfPassing = personalDto.EmployeeYearOfPassing;
                            existingPersonal.EmployeeBoardOrUniversity = personalDto.EmployeeBoardOrUniversity;
                            existingPersonal.EmployeePercentageSecured = personalDto.EmployeePercentageSecured;
                            existingPersonal.EmployeeCgpasecured = personalDto.EmployeeCgpasecured;
                            existingPersonal.EmployeeCertificateImage = personalDto.EmployeeCertificateImage;
                            existingPersonal.EmployeeMarksheetImage = personalDto.EmployeeMarksheetImage;
                            existingPersonal.Status = personalDto.Status;
                            existingPersonal.ModifiedDate = DateTime.Now;
                            existingPersonal.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var personalEntity = new EmployeeEducationDetail
                            {
                                EmployeeEducationDetailsId = personalDto.EmployeeEducationDetailsId != Guid.Empty ? personalDto.EmployeeEducationDetailsId : Guid.NewGuid(),
                                EmployeeId = personalDto.EmployeeId,
                                EmployeeQualification = personalDto.EmployeeQualification,
                                EmployeeYearOfPassing = personalDto.EmployeeYearOfPassing,
                                EmployeeBoardOrUniversity = personalDto.EmployeeBoardOrUniversity,
                                EmployeePercentageSecured = personalDto.EmployeePercentageSecured,
                                EmployeeCgpasecured = personalDto.EmployeeCgpasecured,
                                EmployeeCertificateImage = personalDto.EmployeeCertificateImage,
                                EmployeeMarksheetImage = personalDto.EmployeeMarksheetImage,
                                Status = personalDto.Status,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy
                            };
                            _context.EmployeeEducationDetails.Add(personalEntity);
                        }
                    }
                }

                ///identity--

                if (doc.RootElement.TryGetProperty("IdentificationProofs", out var identificationDetailJson))
                {
                    var identificationList = JsonSerializer.Deserialize<List<EmployeeIdentificationProofsDto>>(identificationDetailJson.GetRawText());

                    if (identificationList != null && identificationList.Any())
                    {
                        var incomingProofs = identificationList
                            .SelectMany(dto => dto.ProofFiles.Select(f => new
                            {
                                dto.EmployeeId,
                                dto.EmployeeIdentificationType,
                                IdentificationNo = f.EmployeeIdentificationNo,
                                ProofImage = f.EmployeeIdentificationProofImages,
                                Status = dto.Status
                            }))
                            .ToList();

                        var employeeIds = incomingProofs.Select(p => p.EmployeeId).Distinct().ToList();
                        var existingProofs = await _context.EmployeeIdentificationProofs
                            .Where(p => employeeIds.Contains(p.EmployeeId))
                            .ToListAsync();

                        foreach (var proof in incomingProofs)
                        {
                            var existing = existingProofs.FirstOrDefault(p =>
                                p.EmployeeId == proof.EmployeeId &&
                                p.EmployeeIdentificationType == proof.EmployeeIdentificationType &&
                                p.EmployeeIdentificationNo == proof.IdentificationNo);

                            if (existing != null)
                            {
                                existing.EmployeeIdentificationProofImage = proof.ProofImage;
                                existing.Status = proof.Status;
                                existing.ModifiedDate = DateTime.Now;
                                existing.ModifiedBy = approvedBy;
                            }
                            else
                            {
                                var newEntity = new EmployeeIdentificationProof
                                {
                                    EmployeeIdentificationProofId = Guid.NewGuid(),
                                    EmployeeId = proof.EmployeeId,
                                    EmployeeIdentificationType = proof.EmployeeIdentificationType,
                                    EmployeeIdentificationNo = proof.IdentificationNo,
                                    EmployeeIdentificationProofImage = proof.ProofImage,
                                    Status = proof.Status,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = approvedBy
                                };
                                _context.EmployeeIdentificationProofs.Add(newEntity);
                            }
                        }

                    }
                }

                ////bankdetail--
                if (doc.RootElement.TryGetProperty("Bankdetail", out var bankDetailJson))
                {
                    var bankDto = JsonSerializer.Deserialize<EmployeeBankDetaelDto>(bankDetailJson.GetRawText());
                    if (bankDto != null)
                    {
                        var existingBank = await _context.EmployeeBankDetails
                            .FirstOrDefaultAsync(b => b.Id == bankDto.Id);

                        if (existingBank != null)
                        {
                            existingBank.AccountNumber = bankDto.AccountNumber;
                            existingBank.Ifsccode = bankDto.Ifsccode;
                            existingBank.MicrCode = bankDto.MicrCode;
                            existingBank.AccountHolderName = bankDto.AccountHolderName;
                            existingBank.BranchName = bankDto.BranchName;
                            existingBank.BranchAddress = bankDto.BranchAddress;
                            existingBank.Bank = bankDto.Bank;
                            existingBank.AccountType = bankDto.AccountType;
                            existingBank.IBANNumber = bankDto.IBANNumber;
                            existingBank.Status = bankDto.Status;
                            existingBank.PaymentType = bankDto.PaymentType;
                            existingBank.CancelledCheque = bankDto.CancelledCheque;
                            existingBank.ModifiedDate = DateTime.Now;
                            existingBank.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var bankEntity = new EmployeeBankDetail
                            {
                                Id = bankDto.Id != Guid.Empty ? bankDto.Id : Guid.NewGuid(),
                                EmployeeId = bankDto.EmployeeId,
                                BankMasterId = bankDto.BankMasterId,
                                AccountNumber = bankDto.AccountNumber,
                                Ifsccode = bankDto.Ifsccode,
                                MicrCode = bankDto.MicrCode,
                                AccountHolderName = bankDto.AccountHolderName,
                                BranchName = bankDto.BranchName,
                                BranchAddress = bankDto.BranchAddress,
                                Bank = bankDto.Bank,
                                AccountType = bankDto.AccountType,
                                IBANNumber = bankDto.IBANNumber,
                                Status = bankDto.Status,
                                PaymentType = bankDto.PaymentType,
                                CancelledCheque = bankDto.CancelledCheque,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy
                            };
                            _context.EmployeeBankDetails.Add(bankEntity);
                        }
                    }
                }

                //stautory--
                if (doc.RootElement.TryGetProperty("Statutorydetail", out var StatutorydetailJson))
                {
                    var bankDto = JsonSerializer.Deserialize<EmployeeStatutoriesIdentityNoDto>(StatutorydetailJson.GetRawText());
                    if (bankDto != null)
                    {
                        var existingBank = await _context.EmployeeStatutoryIdentityNos
                            .FirstOrDefaultAsync(b => b.Id == bankDto.Id);



                        if (existingBank != null)
                        {
                            existingBank.EmployeeId = bankDto.EmployeeId;
                            existingBank.EmployeePanno = bankDto.EmployeePanno;
                            existingBank.TDSRegime = bankDto.TDSRegime;
                            existingBank.EmployeePfno = bankDto.EmployeePfno;
                            existingBank.EmployeeUanno = bankDto.EmployeeUanno;
                            existingBank.EmployeeEsino = bankDto.EmployeeEsino;
                            existingBank.Status = bankDto.Status;
                            existingBank.ModifiedDate = DateTime.Now;
                            existingBank.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var bankEntity = new EmployeeStatutoryIdentityNo
                            {
                                Id = bankDto.Id != Guid.Empty ? bankDto.Id : Guid.NewGuid(),
                                EmployeeId = bankDto.EmployeeId,
                                EmployeePanno = bankDto.EmployeePanno,
                                TDSRegime = bankDto.TDSRegime,
                                EmployeePfno = bankDto.EmployeePfno,
                                EmployeeUanno = bankDto.EmployeeUanno,
                                EmployeeEsino = bankDto.EmployeeEsino,
                                Status = bankDto.Status,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy
                            };
                            _context.EmployeeStatutoryIdentityNos.Add(bankEntity);
                        }
                    }
                }

                //familydetail

                if (doc.RootElement.TryGetProperty("employeeFamilyDetailsDto", out var familyDetailJson))
                {
                    var familyList = JsonSerializer.Deserialize<List<EmployeeFamilyDetailsDto>>(familyDetailJson.GetRawText());

                    if (familyList != null && familyList.Any())
                    {
                        foreach (var bankDto in familyList)
                        {
                            var existingBank = await _context.EmployeeFamilyDetails
                                .FirstOrDefaultAsync(b => b.EmployeeFamilyId == bankDto.EmployeeFamilyId);

                            if (existingBank != null)
                            {
                                existingBank.MemberName = bankDto.MemberName;
                                existingBank.MemberRelation = bankDto.MemberRelation;
                                existingBank.MemberDob = bankDto.MemberDob;
                                existingBank.Status = bankDto.Status;
                                existingBank.ModifiedDate = DateTime.Now;
                                existingBank.ModifiedBy = approvedBy;
                            }
                            else
                            {
                                var bankEntity = new EmployeeFamilyDetail
                                {
                                    EmployeeFamilyId = bankDto.EmployeeFamilyId != Guid.Empty ? bankDto.EmployeeFamilyId : Guid.NewGuid(),
                                    EmployeeId = bankDto.EmployeeId,
                                    MemberName = bankDto.MemberName,
                                    MemberRelation = bankDto.MemberRelation,
                                    MemberDob = bankDto.MemberDob,
                                    Status = bankDto.Status,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = approvedBy
                                };
                                _context.EmployeeFamilyDetails.Add(bankEntity);
                            }
                        }
                    }
                }

                //pfpreviousdetails

                if (doc.RootElement.TryGetProperty("PreviousEmployeeDetails", out var PreviousEmployeeDetailsJson))
                {
                    var pfDto = JsonSerializer.Deserialize<PfPreviousEmployeeDetailsDto>(PreviousEmployeeDetailsJson.GetRawText());
                    if (pfDto != null)
                    {
                        var existingBank = await _context.PfPreviousEmployeeDetails
                            .FirstOrDefaultAsync(b => b.PfPreviousEmployeeDetailId == pfDto.PfPreviousEmployeeDetailId);

                        if (existingBank != null)
                        {
                            existingBank.CompanyName = pfDto.CompanyName;
                            existingBank.UANnumber = pfDto.UANnumber;
                            existingBank.DateOfJoining = pfDto.DateOfJoining;
                            existingBank.DateOfExit = pfDto.DateOfExit;
                            existingBank.IsEPFapplicable = pfDto.IsEPFapplicable;
                            existingBank.Status = pfDto.Status;
                            existingBank.ModifiedDate = DateTime.Now;
                            existingBank.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var bankEntity = new PfPreviousEmployeeDetail
                            {
                                PfPreviousEmployeeDetailId = pfDto.PfPreviousEmployeeDetailId != Guid.Empty ? pfDto.PfPreviousEmployeeDetailId : Guid.NewGuid(),
                                EmployeeId = pfDto.EmployeeId,
                                CompanyName = pfDto.CompanyName,
                                UANnumber = pfDto.UANnumber,
                                DateOfJoining = pfDto.DateOfJoining,
                                DateOfExit = pfDto.DateOfExit,
                                IsEPFapplicable = pfDto.IsEPFapplicable,
                                TotalWorkingExperience = pfDto.TotalWorkingExperience,
                                Status = pfDto.Status,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy
                            };
                            _context.PfPreviousEmployeeDetails.Add(bankEntity);
                        }
                    }
                }

                //employeefamilycontact

                if (doc.RootElement.TryGetProperty("contactfamilydto", out var contactfamilydtoJson))
                {
                    var familyContacts = JsonSerializer.Deserialize<List<EmployeeContactDetaalFamilyDto>>(contactfamilydtoJson.GetRawText());

                    if (familyContacts != null && familyContacts.Any())
                    {
                        foreach (var pfDto in familyContacts)
                        {
                            var existingBank = await _context.EmployeeFamilyContactDetails
                                .FirstOrDefaultAsync(b => b.Id == pfDto.Id);

                            if (existingBank != null)
                            {
                                existingBank.WorkEmailId = pfDto.WorkEmailId;
                                existingBank.PersonalEmailId = pfDto.PersonalEmailId;
                                existingBank.PrimaryMobileNo = pfDto.PrimaryMobileNo;
                                existingBank.SecondaryMobileNo = pfDto.SecondaryMobileNo;
                                existingBank.WorkPhoneNo = pfDto.WorkPhoneNo;
                                existingBank.EmergencyContactNumber = pfDto.EmergencyContactNumber;
                                existingBank.Remark = pfDto.Remark;
                                existingBank.Status = pfDto.Status;
                                existingBank.ModifiedDate = DateTime.Now;
                                existingBank.ModifiedBy = approvedBy;
                            }
                            else
                            {
                                var bankEntity = new EmployeeContactDetailsFamily
                                {
                                    Id = pfDto.Id != Guid.Empty ? pfDto.Id : Guid.NewGuid(),
                                    EmployeeFamilyId = pfDto.EmployeeFamilyId,
                                    WorkEmailId = pfDto.WorkEmailId,
                                    PersonalEmailId = pfDto.PersonalEmailId,
                                    PrimaryMobileNo = pfDto.PrimaryMobileNo,
                                    SecondaryMobileNo = pfDto.SecondaryMobileNo,
                                    WorkPhoneNo = pfDto.WorkPhoneNo,
                                    EmergencyContactNumber = pfDto.EmergencyContactNumber,
                                    Remark = pfDto.Remark,
                                    Status = pfDto.Status,
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = approvedBy
                                };
                                _context.EmployeeFamilyContactDetails.Add(bankEntity);
                            }
                        }
                    }
                }


                temp.Status = "Approved";
                temp.ApprovedBy = approvedBy;
                temp.ApprovedDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ApproveEmployeeDataAsync(ApproveEmployeeRequestDto request, string approvedBy)
        {
            var pendingBatches = await _context.EmployeeTempBatches
                .Where(t => t.EmployeeId == request.EmployeeId && t.Status == "Pending")
                .ToListAsync();

            if (!pendingBatches.Any())
                throw new Exception("No pending batches found for this employee");

            foreach (var temp in pendingBatches)
            {
                using var doc = JsonDocument.Parse(temp.SubmittedDataJson);

                if (doc.RootElement.TryGetProperty("BasicDetail", out var basicDetailJson))
                {
                    var basicDto = JsonSerializer.Deserialize<EmployeeBasicdetaildto>(basicDetailJson.GetRawText());
                    if (basicDto != null)
                    {
                        basicDto.DesignationId = request.DesignationId;
                        basicDto.DepartmentId = request.DepartmentId;
                        basicDto.CompanyId = request.CompanyId;
                        basicDto.CompanyBranchId = request.CompanyBranchId;
                        basicDto.MinimumWagesCategoryId = request.MinimumWagesCategoryId;

                        if (basicDto.DesignationId == Guid.Empty ||
                            basicDto.DepartmentId == Guid.Empty ||
                            basicDto.CompanyId == Guid.Empty ||
                            basicDto.CompanyBranchId == Guid.Empty ||
                            basicDto.MinimumWagesCategoryId == Guid.Empty)
                        {
                            throw new Exception("Designation, Department, Company and Branch must be filled by HR at approval.");
                        }



                        var existing = await _context.EmployeeBasicDetails
                            .FirstOrDefaultAsync(e => e.EmployeeId == basicDto.EmployeeId);

                        if (existing != null)
                        {
                            existing.EmployeeCode = basicDto.EmployeeCode;
                            existing.GroupLeader = basicDto.Group;
                            existing.EmployeeFirstName = basicDto.EmployeeFirstName;
                            existing.EmployeeMiddleName = basicDto.EmployeeMiddleName;
                            existing.EmployeeLastName = basicDto.EmployeeLastName;
                            existing.DateOfJoining = basicDto.DateOfJoining;
                            existing.DateOfExit = basicDto.DateOfExit;
                            existing.Status = 1;
                            existing.DesignationId = basicDto.DesignationId;
                            existing.DepartmentId = basicDto.DepartmentId;
                            existing.CompanyId = basicDto.CompanyId;
                            existing.CompanyBranchId = basicDto.CompanyBranchId;
                            existing.MinimumWagesCategoryId = basicDto.MinimumWagesCategoryId;
                            existing.ModifiedDate = DateTime.Now;
                            existing.ModifiedBy = approvedBy;
                        }
                        else
                        {
                            var entity = new EmployeeBasicDetail
                            {
                                EmployeeId = basicDto.EmployeeId != Guid.Empty ? basicDto.EmployeeId : Guid.NewGuid(),
                                EmployeeCode = basicDto.EmployeeCode,
                                GroupLeader = basicDto.Group,
                                EmployeeFirstName = basicDto.EmployeeFirstName,
                                EmployeeMiddleName = basicDto.EmployeeMiddleName,
                                EmployeeLastName = basicDto.EmployeeLastName,
                                DateOfJoining = basicDto.DateOfJoining,
                                DateOfExit = basicDto.DateOfExit,
                                Status = 1,
                                DesignationId = basicDto.DesignationId,
                                DepartmentId = basicDto.DepartmentId,
                                CompanyId = basicDto.CompanyId,
                                CompanyBranchId = basicDto.CompanyBranchId,
                                MinimumWagesCategoryId = basicDto.MinimumWagesCategoryId,
                                CreatedDate = DateTime.Now,
                                CreatedBy = approvedBy,
                                PayCode = "",
                                PostedInCity = null
                            };
                            _context.EmployeeBasicDetails.Add(entity);
                        }
                    }
                }

                temp.Status = "Approved";
                temp.ApprovedBy = approvedBy;
                temp.ApprovedDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();
        }


        //Pending
        public async Task<List<EmployeeTempBatch>> GetPendingBatchesAsync()
        {
            return await _context.EmployeeTempBatches
                                 .Where(x => x.Status == "Pending")
                                 .ToListAsync();
        }

        // Approved list
        public async Task<List<EmployeeTempBatch>> GetApprovedBatchesAsync()
        {
            return await _context.EmployeeTempBatches
                                 .Where(x => x.Status == "Approved")
                                 .ToListAsync();
        }


        public async Task<DashboardSummaryDto> GetDashboardSummaryDistinctAsync()
        {
            var allRecords = await _context.EmployeeTempBatches.ToListAsync();

            var employeeGroups = allRecords
                .GroupBy(x => x.EmployeeId)
                .ToList();

            int totalEmployees = employeeGroups.Count;
            int pending = 0, approved = 0, inProgress = 0;

            foreach (var group in employeeGroups)
            {
                var statuses = group.Select(x => x.Status).ToList();

                if (statuses.Contains("Pending"))
                    pending++;
                else if (statuses.Contains("InProgress"))
                    inProgress++;
                else if (statuses.All(s => s == "Approved"))
                    approved++;
            }

            return new DashboardSummaryDto
            {
                Pending = pending,
                InProgress = inProgress,
                Completed = approved,
                TotalInvitations = totalEmployees
            };
        }


        public async Task<DashboardSummaryDto> GetDashboardSummaryFromOnBoardStatusesAsync()
        {
            var allRecords = await _context.OnBoardstatuses.ToListAsync();

            int total = allRecords.Count;
            int pending = allRecords.Count(x => x.Status.ToLower() == "pending");
            int inProgress = allRecords.Count(x => x.Status.ToLower() == "inprogress");
            int completed = allRecords.Count(x => x.Status.ToLower() == "approved"
                                               || x.Status.ToLower() == "completed");

            return new DashboardSummaryDto
            {
                TotalInvitations = total,
                Pending = pending,
                InProgress = inProgress,
                Completed = completed
            };
        }

        public async Task<DashboardSummaryDto> GetHRDashboardSummaryFromOnBoardStatusesAsync()
        {
            var allRecords = await _context.HRReviews.ToListAsync();

            int total = allRecords.Count;
            int pending = allRecords.Count(x => x.Status.ToLower() == "pending");
            int inProgress = allRecords.Count(x => x.Status.ToLower() == "inprogress");
            int hold = allRecords.Count(x => x.Status.ToLower() == "hold");
            int completed = allRecords.Count(x => x.Status.ToLower() == "approved"
                                               || x.Status.ToLower() == "completed");

            return new DashboardSummaryDto
            {
                TotalInvitations = total,
                Pending = pending,           
                Completed = completed,
                InProgress = inProgress,
                Hold = hold
            };
        }





        public async Task<List<object>> GetEmployeesByStatusAsync(string status)
        {
            var allRecords = await _context.EmployeeTempBatches
                .Where(x => x.Status == status)
                .ToListAsync();

            var employeeGroups = allRecords
                .GroupBy(x => x.EmployeeId)
                .ToList();

            var result = employeeGroups.Select(group => new
            {
                EmployeeId = group.Key,
                Records = group.Select(r => new
                {
                    r.TempBatchId,
                    r.EmployeeId,
                    r.Status,
                    r.SubmittedBy,
                    r.SubmittedDate,
                    r.ApprovedBy,
                    r.ApprovedDate,
                    r.SubmittedDataJson
                }).ToList()
            }).ToList();

            return result.Cast<object>().ToList();
        }

        public async Task<object> GetEmployeeRecordsAsync(string status, Guid employeeId)
        {
            var records = await _context.EmployeeTempBatches
                .Where(x => x.Status == status && x.EmployeeId == employeeId)
                .ToListAsync();

            if (!records.Any())
                return null;

            var result = new
            {
                EmployeeId = employeeId,
                Status = status,
                Records = records.Select(r => new
                {
                    r.TempBatchId,
                    r.EmployeeId,
                    r.Status,
                    r.SubmittedBy,
                    r.SubmittedDate,
                    r.ApprovedBy,
                    r.ApprovedDate,
                    r.SubmittedDataJson
                }).ToList()
            };

            return result;
        }

        public async Task<List<string>> GetExistingEmailsAsync(List<string> emails)
        {
            return await _context.Employees
                .Where(u => emails.Contains(u.Email.ToLower()))
                .Select(u => u.Email.ToLower())
                .ToListAsync();
        }

        public async Task BulkInsertEmployeesAsync(List<Employee> employees)
        {
            await _context.BulkInsertAsync(employees);
        }



    public async Task UpdateOnboardingStatusFromTempBatchByEmailAsync(string email)
        {
            string emailLower = email.ToLower();

            var batch = await _context.EmployeeTempBatches
                .Where(x => x.SubmittedBy.ToLower() == emailLower)
                .OrderByDescending(x => x.SubmittedDate)
                .FirstOrDefaultAsync();

            if (batch == null) return;

            var onboard = await _context.OnBoardstatuses
                .FirstOrDefaultAsync(o => o.Email.ToLower() == emailLower);

            if (onboard == null) return;

            var status = (batch.Status ?? string.Empty).Trim().ToLower();

            if (status == "pending")
                onboard.Status = "InProgress";
            else if (status == "approved")
                onboard.Status = "Completed";

            await _context.SaveChangesAsync();
        }

     public async Task<OnboardingStatusSummary> UpdateOnboardingStatusFromTempBatchesAsync(Guid employeeId)
        {
            var batch = await _context.EmployeeTempBatches
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.SubmittedDate)
                .FirstOrDefaultAsync();

            if (batch == null) return new OnboardingStatusSummary();

            string employeeEmail = await _context.EmployeeContactDetails
                .Where(x => x.EmployeeId == employeeId)
                .Select(x => x.Email)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(employeeEmail))
            {
                if (!string.IsNullOrEmpty(batch.SubmittedDataJson))
                {
                    var jsonDoc = JsonDocument.Parse(batch.SubmittedDataJson);
                    if (jsonDoc.RootElement.TryGetProperty("contactDetails", out var contact))
                    {
                        if (contact.TryGetProperty("email", out var emailProp))
                        {
                            employeeEmail = emailProp.GetString();
                        }
                        else if (contact.TryGetProperty("Email", out var emailPropCase))
                        {
                            employeeEmail = emailPropCase.GetString();
                        }
                    }
                }
            }

            if (string.IsNullOrEmpty(employeeEmail)) return new OnboardingStatusSummary();

            var onboardList = await _context.OnBoardstatuses
                .Where(o => o.Email.ToLower() == employeeEmail.ToLower())
                .ToListAsync();

            if (!onboardList.Any()) return new OnboardingStatusSummary();

            var status = (batch.Status ?? string.Empty).Trim().ToLower();
            foreach (var onboard in onboardList)
            {
                if (status == "pending")
                    onboard.Status = "InProgress";
                else if (status == "approved")
                    onboard.Status = "Completed";
            }

            await _context.SaveChangesAsync();

            var summary = new OnboardingStatusSummary
            {
                Pending = await _context.OnBoardstatuses.CountAsync(x => x.Status == "Pending"),
                InProgress = await _context.OnBoardstatuses.CountAsync(x => x.Status == "InProgress"),
                Completed = await _context.OnBoardstatuses.CountAsync(x => x.Status == "Completed"),
                TotalUpdated = onboardList.Count
            };

            return summary;
        }


     public async Task<OnboardingStatusSummary> UpdateAllOnboardingStatusesFromTempBatchesAsync()
        {
            var allBatches = await _context.EmployeeTempBatches.ToListAsync();

            var latestBatches = allBatches
                .GroupBy(x => x.EmployeeId)
                .Select(g => g.OrderByDescending(x => x.SubmittedDate).First())
                .ToList();

            var emails = latestBatches
                .Select(batch => GetEmailFromJson(batch.SubmittedDataJson))
                .Where(email => !string.IsNullOrEmpty(email))
                .Select(email => email.ToLower())
                .ToList();

            if (!emails.Any())
                return new OnboardingStatusSummary();

            var onboardStatuses = await _context.OnBoardstatuses
                .Where(o => emails.Contains(o.Email.ToLower()))
                .ToListAsync();

            int updatedCount = 0;

            foreach (var batch in latestBatches)
            {
                string email = GetEmailFromJson(batch.SubmittedDataJson);
                if (string.IsNullOrEmpty(email)) continue;

                var onboard = onboardStatuses
                    .FirstOrDefault(o => o.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
                if (onboard == null) continue;

                MapStatus(batch.Status, onboard);
                updatedCount++;
            }

            await _context.SaveChangesAsync();

            var summary = new OnboardingStatusSummary
            {
                Pending = await _context.OnBoardstatuses.CountAsync(x => x.Status == "Pending"),
                InProgress = await _context.OnBoardstatuses.CountAsync(x => x.Status == "InProgress"),
                Completed = await _context.OnBoardstatuses.CountAsync(x => x.Status == "Completed"),
                TotalUpdated = updatedCount
            };

            return summary;
        }

        private string GetEmailFromJson(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;

            var jsonDoc = JsonDocument.Parse(json);
            if (jsonDoc.RootElement.TryGetProperty("contactDetails", out var contact) &&
                contact.TryGetProperty("Email", out var emailProp))
            {
                return emailProp.GetString();
            }

            return null;
        }

        private void MapStatus(string batchStatus, OnBoardstatus onboard)
        {
            var status = (batchStatus ?? string.Empty).Trim().ToLower();
            if (status == "pending")
                onboard.Status = "InProgress";
            else if (status == "approved")
                onboard.Status = "Completed";
        }

        public async Task<List<EmployeeFormStatus>> GetEmployeeFormStatusesAsync(Guid employeeId)
        {
            var batches = await _context.EmployeeTempBatches
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.SubmittedDate)
                .ToListAsync();

            var batchWithEmail = batches
                .Select(b => new { Batch = b, Email = GetEmailFromJson(b.SubmittedDataJson) })
                .FirstOrDefault(x => !string.IsNullOrEmpty(x.Email));

            if (batchWithEmail == null)
                throw new Exception("Email not found in EmployeeTempBatch JSON");

            var employeeEmail = batchWithEmail.Email;

            var board = await _context.OnBoardstatuses
                .FirstOrDefaultAsync(x => x.Email.ToLower() == employeeEmail.ToLower());

            if (board == null)
                throw new Exception("OnBoardstatus not found for email: " + employeeEmail);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(x => x.Email.ToLower() == employeeEmail.ToLower());

            if (employee == null)
                throw new Exception("Employee not found for email: " + employeeEmail);

            var forms = new List<string>
    {
        "BasicDetail",
        "PersonalDetail",
        "contactDetails",
        "addressDetailRequests",
        "employeeFamilyDetailsDto",
        "contactfamilydto",
        "IdentificationProofs",
        "familydetail",
        "Bankdetail",
        "Educationdetail",
        "Statutorydetail",
        "PreviousEmployeeDetails",
        "EmployeeMedicalDetails",
        "EmployeAggrementDetails"
    };

            var result = new List<EmployeeFormStatus>();

            foreach (var form in forms)
            {
                bool isFilled = batches.Any(b =>
                {
                    try
                    {
                        var json = JObject.Parse(b.SubmittedDataJson);
                        return json[form] != null;
                    }
                    catch
                    {
                        return false;
                    }
                });

                var status = isFilled ? "Completed" : "InProgress";

                var existing = await _context.EmployeeFormStatuses
                    .FirstOrDefaultAsync(x => x.EmployeeId == employeeId && x.FormName == form);

                if (existing != null)
                {
                    existing.Status = status;
                    existing.UpdatedDate = DateTime.UtcNow;
                    result.Add(existing);
                }
                else
                {
                    var newFormStatus = new EmployeeFormStatus
                    {
                        Id = Guid.NewGuid(),
                        EmployeeId = employeeId,
                        BoardId = board.BoardId,
                        FormName = form,
                        Status = status,
                        CreatedDate = DateTime.UtcNow
                    };

                    await _context.EmployeeFormStatuses.AddAsync(newFormStatus);
                    result.Add(newFormStatus);
                }
            }

            await _context.SaveChangesAsync();

            var allFormStatuses = await _context.EmployeeFormStatuses
                .Where(x => x.EmployeeId == employeeId)
                .ToListAsync();

            bool anyInProgress = allFormStatuses.Any(f => f.Status == "InProgress");

            if (board != null)
            {
                var targetStatus = anyInProgress ? "InProgress" : "Completed";
                board.Status = targetStatus;

                // Proactively ensure HRReview record exists when onboarding is complete
                if (board.Status == "Completed")
                {
                    var hrReview = await _context.HRReviews.FirstOrDefaultAsync(x => x.EId == employeeId);
                    
                    string hrStatus = "Pending";
                    var lastBatch = batches.FirstOrDefault();
                    if (lastBatch != null && lastBatch.Status == "Approved")
                        hrStatus = "Completed";

                    if (hrReview == null)
                    {
                        await _context.HRReviews.AddAsync(new HRReview
                        {
                            HrId = Guid.NewGuid(),
                            EId = employeeId,
                            Status = hrStatus,
                            CreatedDate = DateTime.UtcNow
                        });
                    }
                    else if (hrReview.Status.ToLower() == "onboarding") 
                    {
                        hrReview.Status = hrStatus;
                        hrReview.UpdatedDate = DateTime.UtcNow;
                    }
                }

                await _context.SaveChangesAsync();
            }

            return result;
        }


        public async Task<HRReview> SaveHRReviewAsync(Guid employeeId, string status, string remark = null)
        {
            var latestBatch = await _context.EmployeeTempBatches
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.SubmittedDate)
                .FirstOrDefaultAsync();

            if (latestBatch == null)
                throw new Exception("No EmployeeTempBatch found for this employee");

            if (latestBatch.Status == "Approved")
            {
                status = "Completed";
                remark ??= "Auto completed after batch approval";
            }
            else
            {
                if (status == "Hold" && string.IsNullOrWhiteSpace(remark))
                    throw new Exception("Remark is required when status is Hold.");
            }

            var existing = await _context.HRReviews
                .FirstOrDefaultAsync(x => x.EId == employeeId);

            if (existing != null)
            {
                existing.Status = status;
                existing.Remark = remark;
                existing.UpdatedDate = DateTime.UtcNow;
            }
            else
            {
                existing = new HRReview
                {
                    HrId = Guid.NewGuid(),
                    EId = employeeId,
                    Status = status,
                    Remark = remark,
                    CreatedDate = DateTime.UtcNow
                };
                await _context.HRReviews.AddAsync(existing);
            }

            await _context.SaveChangesAsync();
            return existing;
        }


        public async Task<HRReview> GetHRReviewAsync(Guid employeeId)
        {
            var batches = await _context.EmployeeTempBatches
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.SubmittedDate)
                .ToListAsync();

            var batchWithEmail = batches
                .Select(b => new { Batch = b, Email = GetEmailFromJson(b.SubmittedDataJson) })
                .FirstOrDefault(x => !string.IsNullOrEmpty(x.Email));

            string employeeEmail = batchWithEmail?.Email;

            // Fallback: If email not found in batch JSON, try to get it from Employees table
            if (string.IsNullOrEmpty(employeeEmail))
            {
                var employee = await _context.Employees.FindAsync(employeeId.ToString());
                employeeEmail = employee?.Email;
            }

            OnBoardstatus? board = null;
            if (!string.IsNullOrEmpty(employeeEmail))
            {
                board = await _context.OnBoardstatuses
                    .FirstOrDefaultAsync(x => x.Email != null && employeeEmail != null && x.Email.ToLower() == employeeEmail.ToLower());
            }

            string status = "Onboarding";

            if (board != null && board.Status == "Completed")
                status = "Pending";

            var latestBatch = batches.FirstOrDefault();
            if (latestBatch != null && latestBatch.Status == "Approved")
                status = "Completed";

            var existing = await _context.HRReviews
                .FirstOrDefaultAsync(x => x.EId == employeeId);

            if (existing != null)
            {
                // Protect HR-managed statuses from being automatically reverted
                if (existing.Status != "Inprogress" && existing.Status != "Hold" && existing.Status != "Completed")
                {
                    existing.Status = status;
                    existing.UpdatedDate = DateTime.UtcNow;
                }
            }
            else
            {
                existing = new HRReview
                {
                    HrId = Guid.NewGuid(),
                    EId = employeeId,
                    Status = status,
                    Remark = null,
                    CreatedDate = DateTime.UtcNow
                };
                await _context.HRReviews.AddAsync(existing);
            }

            await _context.SaveChangesAsync(); 

            return existing;
        }


        public async Task<List<SD.Nemo.DAL.Models.HRReviewListDto>> GetHRReview(string status)
        {
            var hrReviews = await _context.HRReviews
                .Where(x => x.Status.ToLower() == status.ToLower())
                .ToListAsync();

            if (!hrReviews.Any())
                return new List<SD.Nemo.DAL.Models.HRReviewListDto>();

            var result = new List<SD.Nemo.DAL.Models.HRReviewListDto>();

            foreach (var review in hrReviews)
            {
                Guid reviewEmpId = review.EId;
                string reviewEmpIdStr = reviewEmpId.ToString();

                string firstName = "";
                string lastName = "";
                string email = "";

                // ---------------------------------------------------------------------------
                // Strategy 1: EF Core Lookup (Standard)
                // ---------------------------------------------------------------------------
                var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == reviewEmpIdStr);
                
                if (employee == null) 
                {
                     var potentialMatch = await _context.Employees
                        .Where(x => x.Id == reviewEmpIdStr)
                        .FirstOrDefaultAsync();
                     if (potentialMatch != null) employee = potentialMatch;
                }

                if (employee != null)
                {
                    firstName = employee.FirstName ?? "";
                    lastName = employee.LastName ?? "";
                    email = employee.Email ?? "";
                }

                // ---------------------------------------------------------------------------
                // Strategy 2: EmployeeFormStatus Bridge (Corrected Logic)
                // ---------------------------------------------------------------------------
                // HRReviews.EId matches EmployeeFormStatuses.EmployeeId
                // EmployeeFormStatuses.BoardId matches OnBoardstatuses.BoardId
                // OnBoardstatuses.Email is what we need.
                if (string.IsNullOrEmpty(email))
                {
                    Guid? boardId = null;

                    // 2a. Find BoardId via EmployeeFormStatus
                    var formStatus = await _context.EmployeeFormStatuses
                        .FirstOrDefaultAsync(x => x.EmployeeId == reviewEmpId);
                    
                    if (formStatus == null)
                    {
                        try {
                            // Raw SQL Fallback
                            var rawFormStatuses = await _context.EmployeeFormStatuses
                                .FromSqlRaw($"SELECT * FROM [dbo].[EmployeeFormStatuses] WHERE EmployeeId = '{reviewEmpIdStr}'")
                                .AsNoTracking()
                                .ToListAsync();
                            formStatus = rawFormStatuses.FirstOrDefault();
                        } catch {}
                    }

                    if (formStatus != null)
                    {
                        boardId = formStatus.BoardId;
                    }

                    // 2b. If BoardId found, get Email from OnBoardStatus
                    if (boardId.HasValue)
                    {
                        var onBoard = await _context.OnBoardstatuses
                            .FirstOrDefaultAsync(x => x.BoardId == boardId.Value);

                        if (onBoard == null)
                        {
                            try {
                                var rawOnBoards = await _context.OnBoardstatuses
                                    .FromSqlRaw($"SELECT * FROM [dbo].[OnBoardstatuses] WHERE BoardId = '{boardId.Value}'")
                                    .AsNoTracking()
                                    .ToListAsync();
                                onBoard = rawOnBoards.FirstOrDefault();
                            } catch {}
                        }

                        if (onBoard != null && !string.IsNullOrEmpty(onBoard.Email))
                        {
                            email = onBoard.Email;
                        }
                    }
                }

                // ---------------------------------------------------------------------------
                // Strategy 3: Raw SQL Lookup for Employee (Bypass EF Filters)
                // ---------------------------------------------------------------------------
                if (string.IsNullOrEmpty(email)) // Still try ID match just in case
                {
                    try
                    {
                        var rawEmployee = await _context.Employees
                            .FromSqlRaw($"SELECT * FROM [dbo].[Employees] WHERE Id = '{reviewEmpIdStr}'")
                            .AsNoTracking()
                            .FirstOrDefaultAsync();

                        if (rawEmployee != null)
                        {
                            firstName = rawEmployee.FirstName ?? firstName;
                            lastName = rawEmployee.LastName ?? lastName;
                            email = rawEmployee.Email ?? "";
                        }
                    }
                    catch { }
                }

                // ---------------------------------------------------------------------------
                // Strategy 4: Onboarding Batches (JSON)
                // ---------------------------------------------------------------------------
                if (string.IsNullOrEmpty(email))
                {
                    EmployeeTempBatch? batch = null;

                    // 4a. Try EF Core Batch
                    batch = await _context.EmployeeTempBatches
                        .Where(b => b.EmployeeId == reviewEmpId)
                        .OrderByDescending(b => b.SubmittedDate)
                        .FirstOrDefaultAsync();

                    // 4b. Try Raw SQL Batch
                    if (batch == null)
                    {
                        try
                        {
                             var rawBatches = await _context.EmployeeTempBatches
                                .FromSqlRaw($"SELECT * FROM [dbo].[EmployeeTempBatches] WHERE EmployeeId = '{reviewEmpIdStr}' ORDER BY SubmittedDate DESC")
                                .AsNoTracking()
                                .ToListAsync();
                             batch = rawBatches.FirstOrDefault();

                             if (batch == null)
                             {
                                 // Expensive JSON scan - last resort
                                 var allRawBatches = await _context.EmployeeTempBatches
                                     .FromSqlRaw("SELECT * FROM [dbo].[EmployeeTempBatches]")
                                     .AsNoTracking()
                                     .ToListAsync();
                                 
                                 batch = allRawBatches.FirstOrDefault(b => 
                                     !string.IsNullOrEmpty(b.SubmittedDataJson) && 
                                     b.SubmittedDataJson.Contains(reviewEmpIdStr, StringComparison.OrdinalIgnoreCase));
                             }
                        }
                        catch { }
                    }

                    if (batch != null && !string.IsNullOrEmpty(batch.SubmittedDataJson))
                    {
                        try
                        {
                            var jObj = JObject.Parse(batch.SubmittedDataJson);

                            // Extract Name
                            if (string.IsNullOrEmpty(firstName))
                            {
                                firstName = (jObj["BasicDetail"]?["EmployeeFirstName"] 
                                          ?? jObj["basicDetail"]?["employeeFirstName"]
                                          ?? jObj["basicDetail"]?["EmployeeFirstName"])?.ToString() ?? "";

                                lastName = (jObj["BasicDetail"]?["EmployeeLastName"] 
                                         ?? jObj["basicDetail"]?["employeeLastName"]
                                         ?? jObj["basicDetail"]?["EmployeeLastName"])?.ToString() ?? "";
                            }

                            // Extract Email
                            if (string.IsNullOrEmpty(email))
                            {
                                email = (jObj["contactDetails"]?["Email"] 
                                      ?? jObj["contactDetails"]?["email"]
                                      ?? jObj["ContactDetails"]?["Email"]
                                      ?? jObj["PersonalDetail"]?["Email"]
                                      ?? jObj["personalDetail"]?["email"])?.ToString() ?? "";
                            }
                        }
                        catch { }
                    }
                }

                // ---------------------------------------------------------------------------
                // Strategy 5: Lookup Employee by EMAIL (The "Linker" - Now uses email from OnBoard/Batch)
                // ---------------------------------------------------------------------------
                if (!string.IsNullOrEmpty(email))
                {
                    // 5a. Try Standard
                    if (string.IsNullOrEmpty(firstName))
                    {
                        var empByEmail = await _context.Employees.FirstOrDefaultAsync(e => e.Email == email);
                         if (empByEmail != null)
                        {
                            firstName = empByEmail.FirstName ?? "";
                            lastName = empByEmail.LastName ?? "";
                        }
                    }

                    // 5b. Try Raw SQL (Bypass filters) if still empty
                    if (string.IsNullOrEmpty(firstName))
                    {
                        try
                        {
                            var emailParam = new SqlParameter("@Email", email);
                            var employeeByEmail = await _context.Employees
                                .FromSqlRaw("SELECT * FROM [dbo].[Employees] WHERE Email = @Email", emailParam)
                                .AsNoTracking()
                                .FirstOrDefaultAsync();

                            if (employeeByEmail != null)
                            {
                                firstName = employeeByEmail.FirstName ?? "";
                                lastName = employeeByEmail.LastName ?? "";
                            }
                        }
                        catch { }
                    }
                }
                
                // ---------------------------------------------------------------------------
                // Strategy 6: Basic Details Fallback
                // ---------------------------------------------------------------------------
                 if (string.IsNullOrEmpty(firstName))
                 {
                    var basicDetail = await _context.EmployeeBasicDetails.FirstOrDefaultAsync(x => x.EmployeeId == reviewEmpId);
                    if (basicDetail != null)
                    {
                         firstName = basicDetail.EmployeeFirstName;
                         lastName = basicDetail.EmployeeLastName ?? "";
                    }
                 }

                result.Add(new SD.Nemo.DAL.Models.HRReviewListDto
                {
                    EmployeeId = reviewEmpId,
                    EmployeeName = $"{firstName} {lastName}".Trim(),
                    Email = email,
                    Status = review.Status,
                    Remark = review.Remark,
                    UpdatedDate = review.UpdatedDate ?? review.CreatedDate
                });
            }

            return result;
        }



        public async Task<List<EmployeeOnBoardDto>> GetEmployeeOnBoardListAsync(Guid? byEmployeeId = null)
        {
            var empBatches = await _context.EmployeeTempBatches.ToListAsync();
            var onboardStatuses = await _context.OnBoardstatuses.ToListAsync();

            var employeeList = new List<EmployeeOnBoardDto>();

            foreach (var emp in empBatches)
            {
                if (string.IsNullOrWhiteSpace(emp.SubmittedDataJson))
                    continue;

                var jObj = JObject.Parse(emp.SubmittedDataJson);

                string empId = jObj["BasicDetail"]?["EmployeeId"]?.ToString();
                string empCode = jObj["BasicDetail"]?["EmployeeCode"]?.ToString();
                string firstName = jObj["BasicDetail"]?["EmployeeFirstName"]?.ToString();
                string lastName = jObj["BasicDetail"]?["EmployeeLastName"]?.ToString();
                string email = jObj["contactDetails"]?["Email"]?.ToString();

                Guid parsedEmpId = Guid.TryParse(empId, out var guid) ? guid : Guid.Empty;

                if (byEmployeeId.HasValue && parsedEmpId != byEmployeeId.Value)
                    continue;

                var statusRecord = onboardStatuses
                    .FirstOrDefault(o =>
                        string.Equals(o.Email?.Trim(), email?.Trim(), StringComparison.OrdinalIgnoreCase));

                if (statusRecord == null)
                    continue; 

                employeeList.Add(new EmployeeOnBoardDto
                {
                    EmployeeId = parsedEmpId,
                    EmployeeCode = empCode,
                    EmployeeName = $"{firstName} {lastName}".Trim(),
                    Email = email?.Trim(),
                });
            }

            if (!employeeList.Any())
                throw new Exception("Email does not match in both tables");

            return employeeList;
        }



        public async Task<BranchLeaveEncashmentSetting> AddAsync(BranchLeaveEncashmentSetting entity)
        {
            entity.BranchLeaveId = Guid.NewGuid();
            await _context.BranchLeaveEncashmentSettings.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }


        public async Task<BranchLeaveEncashmentSetting> UpdateAsync(BranchLeaveEncashmentSetting entity)
        {
            var existing = await _context.BranchLeaveEncashmentSettings
                                        .FirstOrDefaultAsync(x => x.BranchLeaveId == entity.BranchLeaveId);
            if (existing == null)
                throw new Exception("Record not found or already deleted.");

            // Map fields
            existing.CompanyBranchId = entity.CompanyBranchId;
            existing.MaxEncashmentDays = entity.MaxEncashmentDays;
            existing.MinLeaveBalance = entity.MinLeaveBalance;
            existing.TaxExemptionLimit = entity.TaxExemptionLimit;
            existing.TDSRate = entity.TDSRate;
            existing.Remark = entity.Remark;
            existing.Status = entity.Status;

            await _context.SaveChangesAsync();
            return existing;
        }





        public async Task DeleteAsync(Guid BranchLeaveId)
        {
            var entity = await _context.BranchLeaveEncashmentSettings.FindAsync(BranchLeaveId);
            if (entity != null)
            {
                _context.BranchLeaveEncashmentSettings.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }



        public async Task<List<BranchLeaveEncashmentSetting>> GetAllAsync()
        {
            var data = await _context.BranchLeaveEncashmentSettings
                        .Include(b => b.CompanyBranch)
                        .ToListAsync();
            return data;
        }



        public async Task<BranchLeaveEncashmentSetting> GetByIdAsync(Guid BranchLeaveId)
        {
            var data = await _context.BranchLeaveEncashmentSettings
                        .Include(b => b.CompanyBranch)
                        .FirstOrDefaultAsync(x => x.BranchLeaveId == BranchLeaveId);
            return data;
        }


        public async Task<LeaveYear> AddleaveyearAsync(LeaveYear entity)
        {
            await _context.LeaveYears.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }


        public async Task<LeaveYear> UpdateleaveyearAsync(LeaveYear entity)
        {
            _context.LeaveYears.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteleaveyearAsync(Guid LeaveYearId)
        {
            var entity = await _context.LeaveYears.FindAsync(LeaveYearId);
            if (entity == null) return false;

            _context.LeaveYears.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<LeaveYear?> GetleaveyearByIdAsync(Guid LeaveYearId)
        {
            var data = await _context.LeaveYears
                .FirstOrDefaultAsync(e => e.LeaveYearId == LeaveYearId);
            return data;
        }


        public async Task<List<LeaveYear>> GetleaveenyearAllAsync()
        {
            var data = await _context.LeaveYears
                .ToListAsync();
            return data;
        }





        public async Task<EmployeeLeaveEncashment> AddleaveEncashmentAsync(EmployeeLeaveEncashment entity)
        {
            entity.EmployeeLeaveEncashmentId = Guid.NewGuid();
            await _context.EmployeeLeaveEncashments.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }


        public async Task<EmployeeLeaveEncashment> UpdateleaveencashmentAsync(EmployeeLeaveEncashment entity)
        {
            _context.EmployeeLeaveEncashments.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteleaveencashmentAsync(Guid EmployeeLeaveEncashmentId)
        {
            var entity = await _context.EmployeeLeaveEncashments.FindAsync(EmployeeLeaveEncashmentId);
            if (entity == null) return false;

            _context.EmployeeLeaveEncashments.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }


         
        public async Task<EmployeeLeaveEncashment?> GetleaveencashmentByIdAsync(Guid EmployeeLeaveEncashmentId)
        {
            var data = await _context.EmployeeLeaveEncashments
                .Include(e => e.EmployeeBasicDetail)
                .Include(e => e.LeaveYear)
                .Include(e => e.LeaveType)
                .FirstOrDefaultAsync(e => e.EmployeeLeaveEncashmentId == EmployeeLeaveEncashmentId);
            return data;
        }

        public async Task AddAnnualComponentAsync(AnnualComponents entity)
        {
            await _context.AnnualComponents.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<EmployeeLeaveEncashment>> GetleaveencashmentAllAsync()
        {
            var data = await _context.EmployeeLeaveEncashments
                .Include(e => e.EmployeeBasicDetail)
                .Include(e => e.LeaveYear)
                .Include(e => e.LeaveType)
                .ToListAsync();
            return data;
        }



        public async Task<List<LeaveTypeMaster>> GetActiveEncashableLeaveTypesAsync()
        {
            return await _context.LeaveTypeMasters
                .Where(x => x.Status == 1 && x.Encashable == true)
                .ToListAsync();
        }






        public async Task<List<EmployeeLeavemaxandminEncashmentDto>> PrepareLeaveEncashment(Guid employeeId, Guid branchId)
        {
            var leaveDetails = await _context.EmployeeleaveDetails
                .Where(x => x.EmployeeId == employeeId && (x.TotalAvailable ?? 0) > 0)
                .ToListAsync();

            if (!leaveDetails.Any())
                return new List<EmployeeLeavemaxandminEncashmentDto>();

            var branchSetting = await _context.BranchLeaveEncashmentSettings
                .FirstOrDefaultAsync(b => b.CompanyBranchId == branchId );

            if (branchSetting == null)
                throw new Exception("Branch setting not found.");

            var encashments = new List<EmployeeLeavemaxandminEncashmentDto>();

            foreach (var leaveDetail in leaveDetails)
            {
                decimal totalAvailable = leaveDetail.TotalAvailable ?? 0;
                decimal noOfDaysToEncash = CalculateNoOfDaysToEncash(totalAvailable, branchSetting);

                var encashment = new EmployeeLeavemaxandminEncashmentDto
                {
                    EmployeeId = employeeId,
                    LeaveTypeMasterId = leaveDetail.LeaveTypeMasterId,
                    NoOfDaysToEncash = (int)Math.Round(noOfDaysToEncash),
                    MaxEncashmentDays = branchSetting.MaxEncashmentDays,
                    MinLeaveBalance = branchSetting.MinLeaveBalance,
                    TaxExemptionLimit = branchSetting.TaxExemptionLimit,
                    TDSRate = branchSetting.TDSRate,
                    ApplicationDate = DateTime.Now.ToString("yyyy-MM-dd"),
                    Status = branchSetting.Status
                };

                encashments.Add(encashment);
            }

            return encashments;
        }

        private decimal CalculateNoOfDaysToEncash(decimal totalAvailable, BranchLeaveEncashmentSetting branchSetting)
        {
            decimal minLeaveBalance = branchSetting.MinLeaveBalance ?? 0;
            decimal noOfDaysToEncash = totalAvailable - minLeaveBalance;

            if (noOfDaysToEncash < 0)
                noOfDaysToEncash = 0;

            decimal maxEncashment = branchSetting.MaxEncashmentDays ?? decimal.MaxValue;

            if (noOfDaysToEncash > maxEncashment)
                noOfDaysToEncash = maxEncashment;

            return noOfDaysToEncash;
        }


        public async Task<UtilityFinancialYear?> GetFinancialYearByDateAsync(DateTime date)
        {
            var financialYears = await _context.UtilityFinancialYears.ToListAsync();

            foreach (var fy in financialYears)
            {
                if (!DateTime.TryParse(fy.FinancialYearStarts, out var startDate))
                    continue; 

                if (!DateTime.TryParse(fy.FinancialYearEnds, out var endDate))
                    continue; 

                if (date >= startDate && date <= endDate)
                    return fy;
            }

            return null;
        }


        public async Task<List<EmployeeLeaveEncashment>> GetLeaveEncashmentByManagerIdAsync(Guid managerId)
        {
            return await _context.EmployeeLeaveEncashments
                .Include(e => e.EmployeeBasicDetail)
                .Where(e => e.EmployeeBasicDetail.ManagerId == managerId)
                .ToListAsync();
        }



        public async Task<List<EmployeeLeaveEncashment>> GetAlllleaveencashmentDashboard()
        {
            var approve = await _context.EmployeeLeaveEncashments
                 .Include( a => a.LeaveYear)
                 .Include( a => a.LeaveType)
                 .Include(a => a.EmployeeBasicDetail)
                 .ThenInclude(e => e.Manager)
                 .ToListAsync();
            return approve;
        }

        public async Task<List<OvertimeDailyDetail>> GetApprovedOvertimeDailyDetailsAsync(List<Guid> employeeIds, DateTime date)
        {
            return await _context.OvertimeDailyDetails
                .Where(ot => employeeIds.Contains(ot.EmployeeID) &&
                            ot.OverTimeDate.HasValue &&
                            ot.OverTimeDate.Value.Date == date.Date &&
                            ot.RequestStatus == "Approved")
                .AsNoTracking()
                .ToListAsync();
        }



        public class EmployeeFormStatuses
        {
            public Guid EmployeeId { get; set; }
            public string FormName { get; set; }
            public string Status { get; set; } 
        }

    }

}








