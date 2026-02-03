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
    public class AttendanceRepository :  IAttendanceRepository
    {
        private readonly SD_NemoDbContext _dbContext;

        public AttendanceRepository(SD_NemoDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        
        public async Task<Guid?> GetEmployeeIdFromUserId(string userId)
        {
            return await _dbContext.EmployeeBasicDetails
                .Where(e => e.EmployeeCode == userId)
                .Select(e => (Guid?)e.EmployeeId)
                .FirstOrDefaultAsync();
        }




        //public async Task SaveAttendanceAsync(EmployeeAttendance attendance)
        //{
        //    _dbContext.EmployeeAttendances.Add(attendance);
        //    await _dbContext.SaveChangesAsync();
        //}

        public async Task<bool> SaveAttendanceListAsync(List<EmployeeAttendance> attendanceEntities)
        {
            _dbContext.EmployeeAttendances.AddRange(attendanceEntities);
            await _dbContext.SaveChangesAsync();
            return true;
        }


        public async Task<List<CompanyBiometricCheckDto>> GetCompaniesWithSalaryProcessTodayAsync()
        {
            var today = DateTime.Today;

            return await _dbContext.Companies
                .Where(c => c.SalaryProcessDate.HasValue && c.SalaryProcessDate.Value.Date == today)
                .Select(c => new CompanyBiometricCheckDto
                {
                    CompanyId = c.CompanyId,
                    CompanyName = c.CompanyName,
                    BiometricUrl = c.BiometricURL
                }).ToListAsync();
        }

        public async Task<bool> SaveMovementAsync(EmployeeMovement movement)
        {
            await _dbContext.EmployeeMovements.AddAsync(movement);
            return await _dbContext.SaveChangesAsync() > 0;
        }

        public async Task<bool> IsDuplicatePunchAsync(Guid employeeId, string type, DateTime timestamp)
        {
            var unixTime = new DateTimeOffset(timestamp.ToUniversalTime()).ToUnixTimeSeconds();
            // Check for same type within 1 minute (60 seconds)
            return await _dbContext.EmployeeMovements
                .AnyAsync(m => m.EmployeeAttendanceSource.EmployeeId == employeeId &&
                               m.MovementType == type &&
                               Math.Abs(m.MovementTimeUnix - unixTime) < 60);
        }

        public async Task<Shift> GetShiftTimingAsync(Guid employeeId)
        {
            var allocation = await _dbContext.ShiftAllocations
                .Include(s => s.Shift)
                .Where(s => s.EmployeeId == employeeId && s.Status == 1)
                .OrderByDescending(s => s.EffectiveDate)
                .FirstOrDefaultAsync();

            return allocation?.Shift;
        }

        public async Task<EmployeeBasicDetail> GetEmployeeDetailsAsync(Guid employeeId)
        {
            return await _dbContext.EmployeeBasicDetails
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        }
        public async Task<Guid?> GetSourceIdByNameAsync(string name)
        {
            return await _dbContext.AttendenceSources
                .Where(s => s.Name == name)
                .Select(s => (Guid?)s.SourceID)
                .FirstOrDefaultAsync();
        }
        public async Task<Guid?> GetEmployeeAttendanceSourceIdAsync(Guid employeeId, string sourceName)
        {
            var source = await _dbContext.AttendenceSources
                .FirstOrDefaultAsync(s => s.Name == sourceName);

            if (source == null) return null;

            var empSource = await _dbContext.EmployeeAttendanceSources
                .FirstOrDefaultAsync(es => es.EmployeeId == employeeId && es.SourceID == source.SourceID);

            if (empSource == null)
            {
                empSource = new EmployeeAttendanceSource
                {
                    EmployeeAttendanceSouceId = Guid.NewGuid(),
                    EmployeeId = employeeId,
                    SourceID = source.SourceID,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "System"
                };
                await _dbContext.EmployeeAttendanceSources.AddAsync(empSource);
                await _dbContext.SaveChangesAsync();
            }

            return empSource.EmployeeAttendanceSouceId;
        }
    }
}
