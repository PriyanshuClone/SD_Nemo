using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using Serilog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
           
            var unique= await _context.AttendenceSources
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
                                     .Include(a => a.CompanyBranch)
                                     .ToListAsync();

            Log.Information("Successfully retrieved {Count} attendance sources from repository.", data.Count);

            Log.Information("Exiting GetAttendencesAsync in DAL.");

            return data;
        }


        public async Task UpdateAttendenceAsync(AttendenceSource attendence)
        {
            _context.AttendenceSources.Update(attendence);
            await _context.SaveChangesAsync();
        }

        //EmployeeMovement DAL Code ---------

        public async Task CreateMovementAsync(EmployeeMovement movement)
        {
            await _context.EmployeeMovements.AddAsync(movement);
            await _context.SaveChangesAsync();
        }

   




        public async Task<List<EmployeeMovement>> GetMovementsByEmployeeIdAsync(Guid employeeId)
        {
            return await _context.EmployeeMovements
                                 .Where(em => em.EmployeeId == employeeId)
                                 .Include(em => em.EmployeeBasicDetails)
                                 .ToListAsync();
        }

        public async Task<List<EmployeeMovement>> GetAllMovementsAsync()
        {
            return await _context.EmployeeMovements
                                        .Include(em => em.EmployeeBasicDetails)
                                        .Include(em => em.AttendanceSources)
                                        .ToListAsync();
        }


        public async Task<List<EmployeeMovement>> GetAllMovementsAsyncc()
        {
            return await _context.EmployeeMovements
                                        .Include(em => em.EmployeeBasicDetails)
                                        .ToListAsync();
        }




        //Employee movement Register

        public async Task<List<EmployeeMovement>> EmployeeMovemenetRegister(DateTime startDate, DateTime endDate)
        {
            var startTimestamp = new DateTimeOffset(startDate).ToUnixTimeSeconds();
            var endTimestamp = new DateTimeOffset(endDate).ToUnixTimeSeconds();

            return await _context.EmployeeMovements
                                 .Include(em => em.EmployeeBasicDetails)
                                 .Include(em => em.AttendanceSources)
                                 .Where(em => em.MovementTimeUnix >= startTimestamp && em.MovementTimeUnix <= endTimestamp)
                                 .ToListAsync();
        }


        //Employee Daily Summary
        public async Task<List<EmployeeMovement>> EmployeeDailySummary()
        {
            var Employee = await _context.EmployeeMovements
                                       .Include(em => em.EmployeeBasicDetails)
                                       .ThenInclude(M => M.Manager)
                                       .Include(em => em.AttendanceSources)
                                       .ToListAsync();
            return Employee;
        }


        public async Task<List<EmployeeMovement>> GetEmployeeMovementsByManagerIdAsync(Guid managerId)
        {
            return await _context.EmployeeMovements
                .Include(em => em.EmployeeBasicDetails) 
                .ThenInclude(ebd => ebd.Manager) 
                .Include(em => em.AttendanceSources) 
                .Where(em => em.EmployeeBasicDetails.ManagerId == managerId) 
                .ToListAsync();
        }



        //public async Task<List<EmployeeBasicDetail>> GetEmployeeMovementsByManagerIdAsync(Guid managerId)
        //{
        //    return await _context.EmployeeBasicDetails
        //        .Where(e => e.ManagerId == managerId)
        //        .Include(e => e.Manager)
        //        .Include( m=> m.EmployeeMovements)
        //        .ToListAsync();
        //}

        //////// Holiday Master  
        public async Task AddholidayMaster(HolidayMaster master)
        {
            await _context.HolidayMasters.AddAsync(master);
            await _context.SaveChangesAsync();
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

        public async Task<IEnumerable<HolidayMaster>> GetAlHolidayMAsterAsync()
        {
            var data = await _context.HolidayMasters
                   .Include(em => em.CompanyBranch)
                .ToListAsync();
            return data;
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

        public async Task<List<RegularizationTypeMaster>> GetRegularizationTypeMaster()
        {
            var master = await _context.RegularizationTypeMasters
                                       //.Include(em => em.EmployeeBasicDetails)                                     
                                       .ToListAsync();
            return master;  
        }


        //AttendanceRegularizationRequest

        public async Task AddRegularizationRequest(AttendanceRegularizationRequest Request)
        {
            if (string.IsNullOrEmpty(Request.RequestStatus))
            {
                Request.RequestStatus = "Pending";
                
            }
            await _context.AttendanceRegularizationRequests.AddAsync(Request);
            await _context.SaveChangesAsync();
        }

        //AttendencemoduleSetup

        public async Task AddAttendanceSetupAsync(TblAttendenceModuleSetup setup)
        {
            await _context.AttendenceModuleSetups.AddAsync(setup);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TblAttendenceModuleSetup>> GetAllAttendanceSetupsAsync()
        {
            var setup= await _context.AttendenceModuleSetups
                .Include(a => a.CompanyBranch)
                .Include(a => a.Weeklyoffs) 
                .ToListAsync();
            return setup;
        }


        public async Task<TblAttendenceModuleSetup> GetAttendanceSetupByIdAsync(int id)
        {
            var data = await _context.AttendenceModuleSetups
                .Include(a => a.CompanyBranch)
                .Include(a => a.Weeklyoffs)
                .FirstOrDefaultAsync(a => a.AttendenceModuleId == id);
            return data;
        }

        public async Task UpdateAttendenceSetup(TblAttendenceModuleSetup master)
        {
            _context.AttendenceModuleSetups.Update(master);
            await _context.SaveChangesAsync();
        }



        public async Task DeleteAttendanceSetupAsync(int id)
        {
            var setup = await _context.AttendenceModuleSetups
                .FirstOrDefaultAsync(a => a.AttendenceModuleId == id);

            if (setup == null)
                throw new Exception("Attendance Setup not found");

            _context.AttendenceModuleSetups.Remove(setup);
            await _context.SaveChangesAsync();
        }




       

        //Leave Master--------
        public async Task AddLeaveMasterAsync(TblLeaveTypeMaster leave)
        {
            await _context.LeaveTypeMasters.AddAsync(leave);
            await _context.SaveChangesAsync();
        }



        public async Task<List<TblLeaveTypeMaster>> GetAllLeaveMasterAsync()
        {    
            var leave = await _context.LeaveTypeMasters
                .Include(em => em.EmployeeBasicDetails).ThenInclude(em=>em.CompanyBranch)
                .ToListAsync();           
            return leave;
        }

        public async Task<TblLeaveTypeMaster> GetAllLeaveMasterbyid(Guid id)
        {
            var data = await _context.LeaveTypeMasters
                .Include(em => em.EmployeeBasicDetails)
                    .ThenInclude(e => e.CompanyBranch)
                .FirstOrDefaultAsync(l => l.LeavetypeId == id);  

            return data;
        }


        public async Task UpdateLeaveMasterAsync(TblLeaveTypeMaster master)
        {
            _context.LeaveTypeMasters.Update(master);
            await _context.SaveChangesAsync();
        }


        //leave SettingMaster
        public async Task AddLeaveSettingMasterAsync(TblLeaveSettingMaster Master)
        {
            await _context.LeaveSettingMasters.AddAsync(Master);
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

        public async Task<List<TblLeaveSettingMaster>> GetAllLeaveSettingMasterAsync()
        {
            var leavemaster = await _context.LeaveSettingMasters
                 .Include(a => a.CompanyBranch)
                .ToListAsync();
            return leavemaster;
        }



        public async Task UpdateLeaveSettingMasterAsync(TblLeaveSettingMaster Master)
        {
            _context.LeaveSettingMasters.Update(Master);
            await _context.SaveChangesAsync();
        }

        //public async Task<TblLeaveSettingMaster> GetAllLeaveSettingMasterbyid(int id)
        //{

        //    var data = await _context.LeaveSettingMasters.FindAsync(id);
        //    return data;
        //}

        public async Task<TblLeaveSettingMaster> GetAllLeaveSettingMasterbyid(Guid id)
        {
            var data = await _context.LeaveSettingMasters
                .Include(ls => ls.CompanyBranch)
                .FirstOrDefaultAsync(ls => ls.LeaveSettingMasterId == id);
            return data;
        }



        public async Task DeleteLeaveSettingMaster(Guid id)
        {
            var data = await _context.LeaveSettingMasters.FindAsync(id);
            if (data != null)
            {
                _context.LeaveSettingMasters.Remove(data);
                await _context.SaveChangesAsync();
            }
        }


        //manager Approvel Screen
        public async Task<List<AttendanceRegularizationRequest>> GetManagerApprovel()
        {
            var approve = await _context.AttendanceRegularizationRequests
                .Include(a => a.EmployeeBasicDetails)
                 .ThenInclude(e => e.Manager)
                 .ThenInclude(ctc => ctc.LeaveTypeMasters)                   
                .Include(a => a.RegularizationTypeMasters)   
                .ThenInclude(lv=> lv.LeaveRequestStatuses)
                .ToListAsync();
            return approve;
        }

       
        //Employee  Dashboard/
        public async Task<List<AttendanceRegularizationRequest>> GetAlllEmployeeDashboard()
        {
            var approve = await _context.AttendanceRegularizationRequests
                 .Include(a => a.EmployeeBasicDetails)
                 .ThenInclude(e => e.Manager)
                 .ThenInclude(ctc => ctc.LeaveTypeMasters)                 
                 .Include(a => a.RegularizationTypeMasters)
                 .ThenInclude(lv=> lv.LeaveRequestStatuses)
                 .ToListAsync();
            return approve;
        }




        //leaveRequestStatus
        public async Task AddLeaveRequestAsync(LeaveRequestStatus status)
        {
            await _context.LeaveRequestStatuses.AddAsync(status);
            await _context.SaveChangesAsync();
        }


        //leaveappy


        public async Task<List<EmployeeBasicDetail>> GetAllEmployeesAsync()
        {
            return await _context.EmployeeBasicDetails.ToListAsync();
        }

        public async Task<EmployeeBasicDetail> GetEmployeeByIdAsync(Guid employeeId)
        {
            return await _context.EmployeeBasicDetails.FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        }

        public async  Task<TblLeaveSettingMaster> GetLeaveSettingByLeaveSettingMasterIdAsync(Guid leaveSettingMasterId)
        {
            var data = await _context.LeaveSettingMasters
                         .FirstOrDefaultAsync(x => x.LeaveSettingMasterId == leaveSettingMasterId);
            return data;
        }

        public async Task<TblLeaveSettingMaster> GetLeaveSettingByLeaveTypeIdAsync(string leaveTypeName)
        {
            return await _context.LeaveSettingMasters.FirstOrDefaultAsync(x => x.LeaveType == leaveTypeName);
        }


        public async Task<List<TblLeaveSettingMaster>> GetAllLeaveSettingsAsync()
        {
            return await _context.LeaveSettingMasters.ToListAsync();
        }

        public async Task<EmployeeleaveDetail> GetEmployeeLeaveDetailsAsync(Guid employeeId, Guid leaveTypeId, Guid financialYearId)
        {
            var data = await _context.EmployeeleaveDetails
                .FirstOrDefaultAsync(x => x.EmployeeId == employeeId
                                       && x.LeavetypeId == leaveTypeId
                                       && x.UtilityFinancialYearId == financialYearId);
            return data;
        }



     
        public async Task<int> GetTotalLeavesAppliedThisMonthAsync(Guid employeeId, Guid leaveTypeId, int month, int year)
        {
            return await _context.LeaveApplys
                .Where(l => l.EmployeeId == employeeId
                            && l.LeavetypeId == leaveTypeId
                            && l.Startdate.Month == month
                            && l.Startdate.Year == year
                            && l.RequestStatus != "Rejected") 
                .SumAsync(l => EF.Functions.DateDiffDay(l.Startdate, l.Enddate) + 1);
        }



        public async Task<List<TblLeaveTypeMaster>> GetAllLeaveTypesAsync()
        {
            return await _context.LeaveTypeMasters.ToListAsync();
        }

        public async Task<List<LeaveApply>> GetAllLeaveApplications()
        {
            var data = await _context.LeaveApplys
                .Include(x => x.EmployeeBasicDetails)
                .Include(x => x.LeaveSettingMaster)
                .Include(x => x.LeaveTypeMaster)
                .ToListAsync();
            return data;
        }



        public async Task AddLeaveApply(LeaveApply apply)
        {
            await _context.LeaveApplys.AddAsync(apply);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateEmployeeLeaveDetailsAsync(EmployeeleaveDetail leaveDetail)
        {
            _context.EmployeeleaveDetails.Update(leaveDetail);
            await _context.SaveChangesAsync();
        }

        public async Task<LeaveApply> GetLeaveApplicationById(Guid LeaveApplyId)
        {
            var data =  await _context.LeaveApplys
                .Include(x => x.EmployeeBasicDetails)
                .Include(x => x.LeaveSettingMaster)
                .Include(x => x.LeaveTypeMaster)
                .FirstOrDefaultAsync(x => x.LeaveApplyId == LeaveApplyId);
            return data;
        }


        public async Task<List<LeaveApply>> GetEmployeeLeaveDetails(Guid employeeId)
        {
            var data = await _context.LeaveApplys
                .Include(x => x.EmployeeBasicDetails)
                .Include(x => x.LeaveSettingMaster)
                .Include(x => x.LeaveTypeMaster)
                .Where(x => x.EmployeeId == employeeId) 
                .ToListAsync(); 

            return data;
        }


        public async Task<bool> UpdateColumnLeaveRequest(Guid id, string? newValue)
        {
            var entity = await _context.LeaveApplys
                .FirstOrDefaultAsync(e => e.LeaveApplyId == id);

            if (entity == null)
            {
                return false;
            }

            entity.RequestStatus = newValue;
            _context.LeaveApplys.Update(entity);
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
                                .FirstOrDefaultAsync(x => x.LeavetypeName == leaveTypeName);

            return leaveType?.LeavetypeId;
        }



        ///leaveapply


        public async Task<List<LeaveApply>> GetleaveRequestsByManagerIdAsync(Guid managerId)
        {
            var laonRequests = await _context.LeaveApplys
                .AsNoTracking()
                .Include(r => r.EmployeeBasicDetails)
                .Include (x => x.LeaveTypeMaster)
                .Where(r => r.EmployeeBasicDetails.ManagerId == managerId && r.RequestStatus == "Pending")
                .ToListAsync();
            return laonRequests;
        }




        public async Task<List<LeaveApply>> GetAllLeaveAction()
        {
            var data = await _context.LeaveApplys
                 .AsNoTracking()
                .Include(x => x.EmployeeBasicDetails)
                .Include(x => x.LeaveTypeMaster)
                 .Where(x => x.RequestStatus == "Approved")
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
                .Include(x => x.EmployeeBasicDetail)
                .Include(x => x.UtilityFinancialYear)
                .Include(x => x.TblLeaveTypeMaster)
                .ToListAsync();
            return data;
        }

        public async Task<List<EmployeeleaveDetail>> GetAllLeavedetailsbyEmployeeid(Guid Employeeid)
        {
            var data = await _context.EmployeeleaveDetails
                .Include(x => x.EmployeeBasicDetail)
                .Include(x => x.UtilityFinancialYear)
                .Include(x => x.TblLeaveTypeMaster)
             .Where(x => x.EmployeeId == Employeeid)
               .ToListAsync();
            return data;
        }





        public async Task<List<DailyAttendanceDto>> GetEmployeeAttendanceSummaryAsync(Guid employeeId, string month, string year)
        {
            if (!int.TryParse(year, out int yearInt))
            {
                throw new ArgumentException("Year must be numeric like '2024'");
            }

            if (!DateTime.TryParseExact(month, "MMMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedMonth))
            {
                throw new ArgumentException("Month name must be full English month like 'July', 'November', etc.");
            }

            int monthInt = parsedMonth.Month;
            var fromDate = new DateTime(yearInt, monthInt, 1);
            var toDate = fromDate.AddMonths(1).AddDays(-1);

            var employeeDetails = await _context.EmployeeBasicDetails
                .Where(e => e.EmployeeId == employeeId)
                .Select(e => new
                {
                    e.CompanyBranchId,
                    e.EmployeeFirstName,
                    e.EmployeeLastName,
                    e.EmployeeCode
                })
                .FirstOrDefaultAsync();

            if (employeeDetails == null)
            {
                throw new Exception("Employee not found");
            }

            var employeeBranchId = employeeDetails.CompanyBranchId;
            var employeeFullName = $"{employeeDetails.EmployeeFirstName} {employeeDetails.EmployeeLastName}";
            var employeeCode = employeeDetails.EmployeeCode;

            var leaves = await _context.LeaveApplys
                .Where(l => l.EmployeeId == employeeId && l.RequestStatus == "Approved" &&
                            l.Startdate <= toDate && l.Enddate >= fromDate)
                .ToListAsync();

            var fromUnix = new DateTimeOffset(fromDate).ToUnixTimeSeconds();
            var toUnix = new DateTimeOffset(toDate).ToUnixTimeSeconds();

            var holidays = await _context.HolidayMasters
                .Where(h => h.CompanyBranchId == employeeBranchId &&
                            h.Date >= fromUnix && h.Date <= toUnix)
                .Select(h => DateTimeOffset.FromUnixTimeSeconds(h.Date).UtcDateTime.Date)
                .ToListAsync();

            var allMovements = await _context.EmployeeMovements
                .Where(m => m.EmployeeId == employeeId &&
                            m.MovementTimeUnix >= fromUnix && m.MovementTimeUnix <= toUnix)
                .ToListAsync();

            var weeklyOffDays = await _context.Weeklyoffs
                .Where(w => w.AttendenceModuleSetups.CompanyBranchId == employeeBranchId)
                .Select(w => w.WeeklyOffDay)
                .ToListAsync();

            var result = new List<DailyAttendanceDto>();

            for (var date = fromDate; date <= toDate; date = date.AddDays(1))
            {
                var dayMovements = allMovements
                    .Where(m => DateTimeOffset.FromUnixTimeSeconds(m.MovementTimeUnix).UtcDateTime.Date == date)
                    .ToList();

                var firstInMovement = dayMovements
                    .Where(m => m.MovementType == "In" || m.MovementType == "Check-In")
                    .OrderBy(m => m.MovementTimeUnix)
                    .FirstOrDefault();

                var lastOutMovement = dayMovements
                    .Where(m => m.MovementType == "Out" || m.MovementType == "Check-Out")
                    .OrderByDescending(m => m.MovementTimeUnix)
                    .FirstOrDefault();

                string firstIn = firstInMovement != null
                    ? DateTimeOffset.FromUnixTimeSeconds(firstInMovement.MovementTimeUnix).UtcDateTime.ToString("hh:mm tt")
                    : "Not Available";

                string lastOut = lastOutMovement != null
                    ? DateTimeOffset.FromUnixTimeSeconds(lastOutMovement.MovementTimeUnix).UtcDateTime.ToString("hh:mm tt")
                    : "Not Available";

                string totalHours = "Not Available";
                if (firstInMovement != null && lastOutMovement != null)
                {
                    var total = DateTimeOffset.FromUnixTimeSeconds(lastOutMovement.MovementTimeUnix).UtcDateTime
                                - DateTimeOffset.FromUnixTimeSeconds(firstInMovement.MovementTimeUnix).UtcDateTime;
                    totalHours = total.ToString(@"hh\:mm");
                }

                string status;
                if (dayMovements.Any())
                    status = "Present";
                else if (leaves.Any(l => l.Startdate.Date <= date && l.Enddate.Date >= date))
                    status = "Leave";
                else if (holidays.Contains(date))
                    status = "Holiday";
                else if (weeklyOffDays.Contains(date.DayOfWeek.ToString()))
                    status = "Weekly Off";
                else
                    status = "Absent";

                result.Add(new DailyAttendanceDto
                {
                    Date = date,
                    Status = status,
                    FirstIn = firstIn,
                    LastOut = lastOut,
                    TotalHours = totalHours,
                    EmployeeName = employeeFullName,
                    EmployeeCode = employeeCode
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


        //public async Task<string> SaveEmployeeMonthlyAttendanceAsync(Guid employeeId, string month, string year)
        //{
        //    var dailyAttendanceList = await GetEmployeeAttendanceSummaryAsync(employeeId, month, year);

        //    var presentDays = dailyAttendanceList.Count(d => d.Status == "Present");
        //    var absentDays = dailyAttendanceList.Count(d => d.Status == "Absent");
        //    var holidays = dailyAttendanceList.Count(d => d.Status == "Holiday");
        //    var weeklyOffs = dailyAttendanceList.Count(d => d.Status == "Weekly Off");
        //    var leaves = dailyAttendanceList.Count(d => d.Status == "Leave");

        //    var employeeAttendance = new EmployeeAttendance
        //    {
        //        EmployeeAttendanceId = Guid.NewGuid(),
        //        EmployeeId = employeeId,
        //        AttendanceMonth = month,
        //        AttendanceYear = year,
        //        WorkingDays = dailyAttendanceList.Count,
        //        PresentDays = presentDays,
        //        AbsentDays = absentDays,
        //        Holidays = holidays,
        //        WeekOffDays = weeklyOffs,
        //        LeavesAvailed = leaves,
        //        CompOffDays = 0,
        //        ArrearDays = 0,
        //        TotalDaysPayable = presentDays + holidays + weeklyOffs + leaves,
        //        Statu = 1,
        //        UtilityFinancialYearId = null,
        //        CreatedDate = DateTime.UtcNow,
        //        CreatedBy = "System"
        //    };

        //    _context.EmployeeAttendances.Add(employeeAttendance);          
        //    await _context.SaveChangesAsync();
        //    return "Attendance Saved Successfully";
        //}


        public async Task<string> SaveEmployeeMonthlyAttendanceAsync(Guid employeeId, string month, string year)
        {
            var dailyAttendanceList = await GetEmployeeAttendanceSummaryAsync(employeeId, month, year);

            var presentDays = dailyAttendanceList.Count(d => d.Status == "Present");
            var absentDays = dailyAttendanceList.Count(d => d.Status == "Absent");
            var holidays = dailyAttendanceList.Count(d => d.Status == "Holiday");
            var weeklyOffs = dailyAttendanceList.Count(d => d.Status == "Weekly Off");
            var leaves = dailyAttendanceList.Count(d => d.Status == "Leave");

            var employeeAttendance = new EmployeeAttendance
            {
                EmployeeAttendanceId = Guid.NewGuid(),
                EmployeeId = employeeId,
                AttendanceMonth = month,
                AttendanceYear = year,
                WorkingDays = dailyAttendanceList.Count,
                PresentDays = presentDays,
                AbsentDays = absentDays,
                Holidays = holidays,
                WeekOffDays = weeklyOffs,
                LeavesAvailed = leaves,
                CompOffDays = 0,
                ArrearDays = 0,
                TotalDaysPayable = presentDays + holidays + weeklyOffs + leaves,
                Statu = 1,
                UtilityFinancialYearId = null,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "System",
                ModifiedBy = "System"
            };

            _context.EmployeeAttendances.Add(employeeAttendance);

            var pendingLeaves = await _context.LeaveApplys
                .Where(l => l.EmployeeId == employeeId && l.RequestStatus == "Pending")
                .ToListAsync();

            foreach (var leave in pendingLeaves)
            {
                leave.RequestStatus = "Rejected";

            }

            var pendingRegularizations = await _context.AttendanceRegularizationRequests
                .Where(r => r.EmployeeId == employeeId && r.RequestStatus == "Pending")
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


        //public async Task<string> SaveAllEmployeesMonthlyAttendanceParallelAsync(string month, string year)
        //{
        //    var allEmployees = await _context.EmployeeBasicDetails
        //                            .Select(e => e.EmployeeId)
        //                            .ToListAsync();

        //    var employeeAttendanceList = new List<EmployeeAttendance>();

        //    foreach (var employeeId in allEmployees)
        //    {
        //        var dailyAttendanceList = await GetEmployeeAttendanceSummaryAsync(employeeId, month, year);

        //        if (dailyAttendanceList == null || !dailyAttendanceList.Any())
        //            continue;

        //        var presentDays = dailyAttendanceList.Count(d => d.Status == "Present");
        //        var absentDays = dailyAttendanceList.Count(d => d.Status == "Absent");
        //        var holidays = dailyAttendanceList.Count(d => d.Status == "Holiday");
        //        var weeklyOffs = dailyAttendanceList.Count(d => d.Status == "Weekly Off");
        //        var leaves = dailyAttendanceList.Count(d => d.Status == "Leave");

        //        var employeeAttendance = new EmployeeAttendance
        //        {
        //            EmployeeAttendanceId = Guid.NewGuid(),
        //            EmployeeId = employeeId,
        //            AttendanceMonth = month,
        //            AttendanceYear = year,
        //            WorkingDays = dailyAttendanceList.Count,
        //            PresentDays = presentDays,
        //            AbsentDays = absentDays,
        //            Holidays = holidays,
        //            WeekOffDays = weeklyOffs,
        //            LeavesAvailed = leaves,
        //            CompOffDays = 0,
        //            ArrearDays = 0,
        //            TotalDaysPayable = presentDays + holidays + weeklyOffs + leaves,
        //            Statu = 1,
        //            UtilityFinancialYearId = null,
        //            CreatedDate = DateTime.UtcNow,
        //            CreatedBy = "System",
        //            ModifiedBy = "System",
        //        };

        //        employeeAttendanceList.Add(employeeAttendance);
        //    }

        //    try
        //    {
        //        if (employeeAttendanceList.Any())
        //        {
        //            await _context.EmployeeAttendances.AddRangeAsync(employeeAttendanceList);

               
        //            await _context.SaveChangesAsync();
        //            return "Attendance Saved Successfully";
        //        }
        //        else
        //        {
        //            return "No attendance data to save.";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return $"Error: {ex.Message} | Inner: {ex.InnerException?.Message}";
        //    }

        //}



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
                var absentDays = dailyAttendanceList.Count(d => d.Status == "Absent");
                var holidays = dailyAttendanceList.Count(d => d.Status == "Holiday");
                var weeklyOffs = dailyAttendanceList.Count(d => d.Status == "Weekly Off");
                var leaves = dailyAttendanceList.Count(d => d.Status == "Leave");

                var employeeAttendance = new EmployeeAttendance
                {
                    EmployeeAttendanceId = Guid.NewGuid(),
                    EmployeeId = employeeId,
                    AttendanceMonth = month,
                    AttendanceYear = year,
                    WorkingDays = dailyAttendanceList.Count,
                    PresentDays = presentDays,
                    AbsentDays = absentDays,
                    Holidays = holidays,
                    WeekOffDays = weeklyOffs,
                    LeavesAvailed = leaves,
                    CompOffDays = 0,
                    ArrearDays = 0,
                    TotalDaysPayable = presentDays + holidays + weeklyOffs + leaves,
                    Statu = 1,
                    UtilityFinancialYearId = null,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = "System",
                    ModifiedBy = "System",
                };

                employeeAttendanceList.Add(employeeAttendance);

                var pendingLeaves = await _context.LeaveApplys
                    .Where(l => l.EmployeeId == employeeId && l.RequestStatus == "Pending")
                    .ToListAsync();

                foreach (var leave in pendingLeaves)
                {
                    leave.RequestStatus = "Rejected";
                }

                var pendingRegularizations = await _context.AttendanceRegularizationRequests
                    .Where(r => r.EmployeeId == employeeId && r.RequestStatus == "Pending")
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



    }

}
