using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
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


        private readonly ITenantDbContextFactory _dbContextFactory;
        public EmployeeAttendance_DL(ITenantDbContextFactory dbContextFactory)
            {
                _dbContextFactory = dbContextFactory;
            }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<EmployeeAttendance> CreateEmployeeAttendance(EmployeeAttendance employeeAttendances)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeAttendances);
                _SD_NemoDbContext.SaveChanges();
          

            return employeeAttendances;
        }

        public async Task<EmployeeAttendance> EmployeeAttendanceByEmployeeIdMonthAndYear(Guid EmployeeID ,string month , string Year )
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeAttendance = await _SD_NemoDbContext.EmployeeAttendances.Include(Eb => Eb.EmployeeBasicDetail)
             .FirstOrDefaultAsync(x => x.EmployeeId == EmployeeID && x.AttendanceMonth == month && x.AttendanceYear == Year); ;

            return EmployeeAttendance;

        }


        public List<EmployeeAttendance> EmployeeAttendanceListByMonth(string Month)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
                return result.EmployeeAttendances.Where(X => X.AttendanceMonth == Month)
                .Include(Eb => Eb.EmployeeBasicDetail)
                .ToList();
         }


         public async Task<EmployeeAttendance> EmployeeAttendanceById(Guid guidEmployeeAttendanceId)
         {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeAttendance = await _SD_NemoDbContext.EmployeeAttendances.Include(Eb => Eb.EmployeeBasicDetail)
                 .FirstOrDefaultAsync(x => x.EmployeeAttendanceId == guidEmployeeAttendanceId); ;
               
                return EmployeeAttendance;

         }


        public async Task<List<EmployeeAttendance>> EmployeeAttendanceUpdate(List<EmployeeAttendance> employeeAttendances)
        {
            using var _SD_NemoDbContext = GetDbContext();
            foreach (var Data in employeeAttendances)
            {

                _SD_NemoDbContext.Entry(Data).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();
            }
            return employeeAttendances;


        }

        
         public async Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId)
         {
            using var _SD_NemoDbContext = GetDbContext();
            var CompanyToDelet = await _SD_NemoDbContext.EmployeeAttendances.FirstOrDefaultAsync(x => x.EmployeeAttendanceId == guidEmployeeAttendanceId);
                var result = _SD_NemoDbContext.EmployeeAttendances.Remove(CompanyToDelet);
                await _SD_NemoDbContext.SaveChangesAsync();
                return true;
         }

        public async Task<Dictionary<string, List<EmployeeAttendance>>> GetMonthlyEmployeeAttendanceAsync()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var attendanceData = await _SD_NemoDbContext.EmployeeAttendances
                .Include(e => e.EmployeeBasicDetail)
                .ToListAsync();

            // Group by a composite key combining AttendanceMonth and AttendanceYear
            var groupedByMonthYear = attendanceData
                .GroupBy(a => $"{a.AttendanceMonth}-{a.AttendanceYear}")
                .ToDictionary(g => g.Key, g => g.ToList());

            return groupedByMonthYear;
        }



    }

}
