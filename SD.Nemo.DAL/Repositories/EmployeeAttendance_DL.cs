using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class EmployeeAttendance_DL : IEmployeeAttendance_DL
    {


        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public EmployeeAttendance_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }


        public async Task<EmployeeAttendance> CreateEmployeeAttendance(EmployeeAttendance employeeAttendances)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeAttendances);
            _SD_NemoDbContext.SaveChanges();

            return employeeAttendances;
        }



        public async Task<EmployeeAttendance> CreateEmployeeAttendanceAsync(EmployeeAttendance employeeAttendance)
        {
            await _SD_NemoDbContext.EmployeeAttendances.AddAsync(employeeAttendance);
            await _SD_NemoDbContext.SaveChangesAsync();

            var savedData = await _SD_NemoDbContext.EmployeeAttendances
                .Include(ea => ea.EmployeeBasicDetail)
                    .ThenInclude(ebd => ebd.Designation)
                .FirstOrDefaultAsync(ea => ea.EmployeeAttendanceId == employeeAttendance.EmployeeAttendanceId);

            return savedData;
        }

        // Get LeaveTypeMaster by LeaveTypeName
        public async Task<LeaveTypeMaster> GetLeaveTypeMasterByNameAsync(string leaveTypeName)
        {
            return await _SD_NemoDbContext.LeaveTypeMasters
                .FirstOrDefaultAsync(lt => lt.LeaveTypeName == leaveTypeName);
        }

        // Get EmployeeleaveDetail by EmployeeId, LeaveTypeMasterId, and LeaveYearId
        public async Task<EmployeeleaveDetail> GetEmployeeleaveDetailAsync(Guid employeeId, Guid leaveTypeMasterId, Guid leaveYearId)
        {
            return await _SD_NemoDbContext.EmployeeleaveDetails
                .FirstOrDefaultAsync(el => el.EmployeeId == employeeId &&
                                         el.LeaveTypeMasterId == leaveTypeMasterId &&
                                         el.LeaveYearId == leaveYearId);
        }

        // Insert EmployeeleaveDetail
        public async Task InsertEmployeeLeaveDetailAsync(EmployeeleaveDetail leaveDetail)
        {
            await _SD_NemoDbContext.EmployeeleaveDetails.AddAsync(leaveDetail);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        // Update EmployeeleaveDetail
        public async Task UpdateEmployeeLeaveDetailAsync(EmployeeleaveDetail leaveDetail)
        {
            _SD_NemoDbContext.EmployeeleaveDetails.Update(leaveDetail);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public async Task InsertEmployeeLeaveAsync(LeaveTypeMaster leave)
        {
            _SD_NemoDbContext.LeaveTypeMasters.Add(leave);
            await _SD_NemoDbContext.SaveChangesAsync();
        }





        public async Task<EmployeeAttendance> EmployeeAttendanceByEmployeeIdMonthAndYear(Guid EmployeeID, string month, string Year)
        {

            var EmployeeAttendance = await _SD_NemoDbContext.EmployeeAttendances.Include(Eb => Eb.EmployeeBasicDetail)
             .FirstOrDefaultAsync(x => x.EmployeeId == EmployeeID && x.AttendanceMonth == month && x.AttendanceYear == Year); ;

            return EmployeeAttendance;

        }


        public List<EmployeeAttendance> EmployeeAttendanceListByMonth(string Month)
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeAttendances.Where(X => X.AttendanceMonth == Month)
            .Include(Eb => Eb.EmployeeBasicDetail)
            .ToList();
        }


        public async Task<EmployeeAttendance> EmployeeAttendanceById(Guid guidEmployeeAttendanceId)
        {

            var EmployeeAttendance = await _SD_NemoDbContext.EmployeeAttendances.Include(Eb => Eb.EmployeeBasicDetail)
             .FirstOrDefaultAsync(x => x.EmployeeAttendanceId == guidEmployeeAttendanceId); ;

            return EmployeeAttendance;

        }


        public async Task<List<EmployeeAttendance>> EmployeeAttendanceUpdate(List<EmployeeAttendance> employeeAttendances)
        {
            foreach (var Data in employeeAttendances)
            {

                _SD_NemoDbContext.Entry(Data).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();
            }
            return employeeAttendances;


        }


        public async Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId)
        {
            var CompanyToDelet = await _SD_NemoDbContext.EmployeeAttendances.FirstOrDefaultAsync(x => x.EmployeeAttendanceId == guidEmployeeAttendanceId);
            var result = _SD_NemoDbContext.EmployeeAttendances.Remove(CompanyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




        //public async Task<Dictionary<string, List<EmployeeAttendance>>> GetMonthlyEmployeeAttendanceAsync()
        //{
        //    var attendanceData = await _SD_NemoDbContext.EmployeeAttendances.Include(e => e.EmployeeBasicDetail).ToListAsync();
        //    var groupedByMonth = attendanceData
        //        .GroupBy(a => a.AttendanceMonth)
        //        .ToDictionary(g => g.Key, g => g.ToList());

        //    return groupedByMonth;
        //}

        public async Task<Dictionary<string, List<EmployeeAttendance>>> GetMonthlyEmployeeAttendanceAsync()
        {
            var attendanceData = await _SD_NemoDbContext.EmployeeAttendances
                .Include(e => e.EmployeeBasicDetail)
                .ToListAsync();

            var groupedByMonthYear = attendanceData
                .GroupBy(a => $"{a.AttendanceMonth}-{a.AttendanceYear}")
                .ToDictionary(g => g.Key, g => g.ToList());

            return groupedByMonthYear;
        }





        public async Task<List<string>> GetStaticLeaveTypesAsync()
        {
            return await Task.FromResult(new List<string>
         {
          "CL", "EL", "SL", "ML", "OD", "COFF", "LWP"
         });
        }


        public async Task<Guid?> GetEmployeeCtcIdByEmployeeIdAsync(Guid employeeId)
        {
            var record = await _SD_NemoDbContext.EmployeeCtcs
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId && e.Status == 1);

            return record?.EmployeeCtcId;
        }

        public async Task<Guid?> GetPayHeadIdByNameAsync(string payHeadName)
        {
            var record = await _SD_NemoDbContext.PayHeads
                .FirstOrDefaultAsync(p => p.PayHeadName == payHeadName);

            return record?.PayHeadId;
        }


        public async Task<List<EmployeeCtcDetail>> GetCtcDetailsByEmployeeIdAsync(Guid employeeId)
        {
            var employeeCtcId = await _SD_NemoDbContext.EmployeeCtcs
                .Where(x => x.EmployeeId == employeeId)
                .Select(x => x.EmployeeCtcId)
                .FirstOrDefaultAsync();

            if (employeeCtcId == Guid.Empty)
                return null;

            return await _SD_NemoDbContext.EmployeeCtcDetails
                .Include(x => x.PayHead) 
                .Where(x => x.EmployeeCtcId == employeeCtcId)
                .ToListAsync();
        }


        ////public async Task InsertCtcDetailAsync(EmployeeCtcDetail detail)
        ////{
        ////    await _SD_NemoDbContext.EmployeeCtcDetails.AddAsync(detail);
        ////    await _SD_NemoDbContext.SaveChangesAsync();
        ////}


        public async Task InsertCtcDetailAsync(EmployeeCtcDetail detail)
        {
            var existingDetail = await _SD_NemoDbContext.EmployeeCtcDetails
                .FirstOrDefaultAsync(x => x.EmployeeCtcId == detail.EmployeeCtcId && x.PayHeadId == detail.PayHeadId);

            if (existingDetail != null)
            {
                existingDetail.Value = detail.Value;
                existingDetail.ModifiedDate = DateTime.Now;
                existingDetail.ModifiedBy = detail.ModifiedBy;

                _SD_NemoDbContext.EmployeeCtcDetails.Update(existingDetail);
            }
            else
            {
                await _SD_NemoDbContext.EmployeeCtcDetails.AddAsync(detail);
            }

            await _SD_NemoDbContext.SaveChangesAsync();
        }



        public async Task<Dictionary<string, List<EmployeeAttendance>>> GetMonthlyEmployeeAttendanceAndctc()
        {
            var attendanceData = await _SD_NemoDbContext.EmployeeAttendances
                .Include(e => e.EmployeeBasicDetail)
                .ToListAsync();

            var groupedByMonthYear = attendanceData
                .GroupBy(a => $"{a.AttendanceMonth}-{a.AttendanceYear}")
                .ToDictionary(g => g.Key, g => g.ToList());

            return groupedByMonthYear;
        }




        public async Task<LeaveApply> CreateLeaveApply(LeaveApply leaveApply)
        {
            await _SD_NemoDbContext.LeaveApplys.AddAsync(leaveApply);  
            await _SD_NemoDbContext.SaveChangesAsync();                

            return leaveApply;
        }

        public async Task<List<LeaveTypeMaster>> GetAllLeaveTypes()
        {
            return await _SD_NemoDbContext.LeaveTypeMasters.ToListAsync();
        }




        //======================history----------------------------------

        public async Task<List<EmployeeAttendance>> GetOldEmployeeAttendencesAsync(DateTime cutoffDate)
        {
            return await _SD_NemoDbContext.EmployeeAttendances
                .Where(e => e.CreatedDate < cutoffDate)
                .ToListAsync();
        }


        public async Task AddHistoryRecordsAsync(List<Hist_EmployeeAttendance> historyData)
        {
            await _SD_NemoDbContext.Hist_EmployeeAttendances.AddRangeAsync(historyData);
        }

        public void RemoveOldAttendences(List<EmployeeAttendance> oldContacts)
        {
            _SD_NemoDbContext.EmployeeAttendances.RemoveRange(oldContacts);
        }

        public async Task<List<EmployeeAttendance>> GetEmployeeAttendancesAsync(List<Guid> employeeIds, string month, string year)
        {
            return await _SD_NemoDbContext.EmployeeAttendances
                .Where(ea => employeeIds.Contains(ea.EmployeeId) && ea.AttendanceMonth == month && ea.AttendanceYear == year)
                .ToListAsync();
        }

        public async Task<List<EmployeeCtc>> GetEmployeeCtcsByEmployeeIdsAsync(List<Guid> employeeIds)
        {
            return await _SD_NemoDbContext.EmployeeCtcs
                .Where(ec => employeeIds.Contains(ec.EmployeeId) && ec.Status == 1)
                .ToListAsync();
        }

        public async Task<List<EmployeeCtcDetail>> GetEmployeeCtcDetailsByCtcIdsAsync(List<Guid> ctcIds)
        {
            return await _SD_NemoDbContext.EmployeeCtcDetails
                .Where(ecd => ctcIds.Contains(ecd.EmployeeCtcId))
                .ToListAsync();
        }

        public async Task<List<EmployeeleaveDetail>> GetEmployeeLeaveDetailsAsync(List<Guid> employeeIds, Guid leaveYearId)
        {
            return await _SD_NemoDbContext.EmployeeleaveDetails
                .Where(eld => employeeIds.Contains(eld.EmployeeId) && eld.LeaveYearId == leaveYearId)
                .ToListAsync();
        }

        public async Task<List<PayHead>> GetAllPayHeadsAsync()
        {
            return await _SD_NemoDbContext.PayHeads.ToListAsync();
        }

        public async Task AddEmployeeAttendancesAsync(List<EmployeeAttendance> attendances)
        {
            await _SD_NemoDbContext.EmployeeAttendances.AddRangeAsync(attendances);
        }

        public void RemoveEmployeeAttendances(List<EmployeeAttendance> attendances)
        {
            _SD_NemoDbContext.EmployeeAttendances.RemoveRange(attendances);
        }

        public async Task AddOrUpdateEmployeeLeaveDetailsAsync(List<EmployeeleaveDetail> leaveDetails)
        {
            if (!leaveDetails.Any()) return;

            var employeeIds = leaveDetails.Select(x => x.EmployeeId).Distinct().ToList();
            var leaveYearIds = leaveDetails.Select(x => x.LeaveYearId).Distinct().ToList();

            var existingDetails = await _SD_NemoDbContext.EmployeeleaveDetails
                .Where(eld => employeeIds.Contains(eld.EmployeeId) && leaveYearIds.Contains(eld.LeaveYearId))
                .ToListAsync();

            foreach (var detail in leaveDetails)
            {
                var existing = existingDetails.FirstOrDefault(eld => 
                    eld.EmployeeId == detail.EmployeeId && 
                    eld.LeaveTypeMasterId == detail.LeaveTypeMasterId && 
                    eld.LeaveYearId == detail.LeaveYearId);
                
                if (existing != null)
                {
                    existing.Availed = detail.Availed;
                    _SD_NemoDbContext.EmployeeleaveDetails.Update(existing);
                }
                else
                {
                    await _SD_NemoDbContext.EmployeeleaveDetails.AddAsync(detail);
                }
            }
        }

        public async Task AddOrUpdateCtcDetailsAsync(List<EmployeeCtcDetail> ctcDetails)
        {
            if (!ctcDetails.Any()) return;

            var ctcIds = ctcDetails.Select(x => x.EmployeeCtcId).Distinct().ToList();

            var existingDetails = await _SD_NemoDbContext.EmployeeCtcDetails
                .Where(x => ctcIds.Contains(x.EmployeeCtcId))
                .ToListAsync();

            foreach (var detail in ctcDetails)
            {
                var existing = existingDetails.FirstOrDefault(x => 
                    x.EmployeeCtcId == detail.EmployeeCtcId && x.PayHeadId == detail.PayHeadId);
                
                if (existing != null)
                {
                    existing.Value = detail.Value;
                    existing.ModifiedDate = DateTime.Now;
                    existing.ModifiedBy = detail.ModifiedBy;
                    _SD_NemoDbContext.EmployeeCtcDetails.Update(existing);
                }
                else
                {
                    await _SD_NemoDbContext.EmployeeCtcDetails.AddAsync(detail);
                }
            }
        }

        public async Task AddLeaveAppliesAsync(List<LeaveApply> leaveApplies)
        {
            await _SD_NemoDbContext.LeaveApplys.AddRangeAsync(leaveApplies);
        }

        public async Task RemoveLeaveAppliesAsync(List<LeaveApply> leaveApplies)
        {
            _SD_NemoDbContext.LeaveApplys.RemoveRange(leaveApplies);
            await Task.CompletedTask;
        }

        public async Task<List<LeaveApply>> GetLeaveAppliesByEmployeeIdsAndDatesAsync(List<Guid> employeeIds, int month, int year)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            return await _SD_NemoDbContext.LeaveApplys
                .Where(l => employeeIds.Contains(l.EmployeeId) && 
                           ((l.Startdate >= startDate && l.Startdate <= endDate) || 
                            (l.Enddate >= startDate && l.Enddate <= endDate)))
                .ToListAsync();
        }

        public async Task DeleteLeaveAppliesByAttendanceId(Guid employeeAttendanceId)
        {
            // Fix: This was previously deleting ALL leave records. 
            // However, LeaveApply model doesn't have EmployeeAttendanceId.
            // Assuming we should delete by EmployeeId for the month/year of that attendance.
            var attendance = await _SD_NemoDbContext.EmployeeAttendances.FindAsync(employeeAttendanceId);
            if (attendance != null)
            {
                int month = int.Parse(attendance.AttendanceMonth);
                int year = int.Parse(attendance.AttendanceYear);
                var leavesToDelete = await GetLeaveAppliesByEmployeeIdsAndDatesAsync(new List<Guid> { attendance.EmployeeId }, month, year);
                _SD_NemoDbContext.LeaveApplys.RemoveRange(leavesToDelete);
                await _SD_NemoDbContext.SaveChangesAsync();
            }
        }

        public async Task SaveChangesAsync()
        {
            await _SD_NemoDbContext.SaveChangesAsync();
        }



        public async Task<List<Hist_EmployeeAttendance>> GetAllHist_EmployeeAttendence()
        {
            var data = await _SD_NemoDbContext.Hist_EmployeeAttendances.ToListAsync();
            return data;
        }



        public async Task<List<Hist_EmployeeAttendance>> GetAllEmployeeHistoryAttendance()
        {
            var histData = _SD_NemoDbContext.Hist_EmployeeAttendances
                .Select(x => new Hist_EmployeeAttendance
                {
                    TableName = "Hist_EmployeeAttendance",
                    EmployeeAttendanceId = x.EmployeeAttendanceId,
                    EmployeeId = x.EmployeeId,
                    LeaveYearId = x.LeaveYearId,
                    AttendanceMonth = x.AttendanceMonth,
                    AttendanceYear = x.AttendanceYear,
                    WorkingDays = x.WorkingDays,
                    PresentDays = x.PresentDays,
                    AbsentDays = x.AbsentDays,
                    Holidays = x.Holidays,
                    WeekOffDays = x.WeekOffDays,
                    CompOffDays = x.CompOffDays,
                    LeavesAvailed = x.LeavesAvailed,
                    ArrearDays = x.ArrearDays,
                    TotalDaysPayable = x.TotalDaysPayable,
                    NormalDayOvertime = x.NormalDayOvertime,
                    WeekOfDayOvetime = x.WeekOfDayOvetime,
                    Status = x.Status,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate,
                    CreatedBy = x.CreatedBy,
                    ModifiedBy = x.ModifiedBy,
                    ArchivedOn = x.ArchivedOn
                });

            var currentData = _SD_NemoDbContext.EmployeeAttendances
                .Select(x => new Hist_EmployeeAttendance
                {
                    TableName = "EmployeeAttendances",
                    EmployeeAttendanceId = x.EmployeeAttendanceId,
                    EmployeeId = x.EmployeeId,
                    LeaveYearId = x.LeaveYearId,
                    AttendanceMonth = x.AttendanceMonth,
                    AttendanceYear = x.AttendanceYear,
                    WorkingDays = x.WorkingDays,
                    PresentDays = x.PresentDays,
                    AbsentDays = x.AbsentDays,
                    Holidays = x.Holidays,
                    WeekOffDays = x.WeekOffDays,
                    CompOffDays = x.CompOffDays,
                    LeavesAvailed = x.LeavesAvailed,
                    ArrearDays = x.ArrearDays,
                    TotalDaysPayable = x.TotalDaysPayable,
                    NormalDayOvertime = x.NormalDayOvertime,
                    WeekOfDayOvetime = x.WeekOfDayOvetime,
                    Status = x.Status,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate,
                    CreatedBy = x.CreatedBy,
                    ModifiedBy = x.ModifiedBy,
                    ArchivedOn = DateTime.MinValue 
                });


            var result = await histData
                 .Union(currentData)
                 .ToListAsync();

            return result;
        }







        public async Task<List<Hist_Employeemovement>> GetAllHist_EmployeeMovement()
        {
            var data = await _SD_NemoDbContext.Hist_Employeemovements.ToListAsync();
            return data;
        }

        public async Task<List<Hist_Employeemovement>> GetAllEmployeeMovementHistory()
        {
            var histData = _SD_NemoDbContext.Hist_Employeemovements
             .Select(x => new Hist_Employeemovement
           {
             TableName = "Hist_Employeemovements",
            MovementID = x.MovementID,
            EmployeeAttendanceSouceId = x.EmployeeAttendanceSouceId,
            EmployeeAttendanceSource = x.EmployeeAttendanceSource,
            MovementType = x.MovementType,
            MovementTimeUnix = x.MovementTimeUnix,
            LateIn = x.LateIn,
            EarlyOut = x.EarlyOut,
            CreatedDate = x.CreatedDate,
            ModifiedDate = x.ModifiedDate,
            CreatedBy = x.CreatedBy,
            ModifiedBy = x.ModifiedBy,
            ArchivedOn = x.ArchivedOn
           });
            var currentData = _SD_NemoDbContext.EmployeeMovements
                    .Select(x => new Hist_Employeemovement
                    {
                        TableName = "EmployeeMovements",
                        MovementID = x.MovementID,
                        EmployeeAttendanceSouceId = x.EmployeeAttendanceSouceId,
                        EmployeeAttendanceSource = x.EmployeeAttendanceSource,
                        MovementType = x.MovementType,
                        MovementTimeUnix = x.MovementTimeUnix,
                        LateIn = null,
                        EarlyOut = null,
                        CreatedDate = x.CreatedDate,
                        ModifiedDate = x.ModifiedDate,
                        CreatedBy = x.CreatedBy,
                        ModifiedBy = x.ModifiedBy,
                        ArchivedOn = DateTime.MinValue 
                    });

            var result = await histData
                 .Union(currentData)
                 .ToListAsync();

            return result;
        }




    }

}
