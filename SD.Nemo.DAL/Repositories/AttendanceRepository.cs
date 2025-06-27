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

    }
}
