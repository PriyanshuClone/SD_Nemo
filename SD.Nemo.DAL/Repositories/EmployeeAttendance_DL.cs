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
        

            private readonly SD_NemoDbContext _SD_NemoDbContext;
            public EmployeeAttendance_DL(SD_NemoDbContext SD_NemoDbContext)
            {
                _SD_NemoDbContext = SD_NemoDbContext;
            }
            public async Task<EmployeeAttendance> CreateEmployeeAttendance(EmployeeAttendance employeeAttendance)
            {
                var result = await _SD_NemoDbContext.AddAsync(employeeAttendance);
                _SD_NemoDbContext.SaveChanges();
                return employeeAttendance;
            }

            public List<EmployeeAttendance> EmployeeAttendanceList()
            {
                var result = _SD_NemoDbContext;
                return result.EmployeeAttendances.ToList();
            }

            public async Task<EmployeeAttendance> EmployeeAttendanceById(Guid guidEmployeeAttendanceId)
            {

                var EmployeeAttendance = await _SD_NemoDbContext.EmployeeAttendances.FindAsync(guidEmployeeAttendanceId);
               
                return EmployeeAttendance;

            }
            public async Task<EmployeeAttendance> EmployeeAttendanceUpdate(EmployeeAttendance employeeAttendance)
            {
                _SD_NemoDbContext.Entry(employeeAttendance).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();
                return employeeAttendance;
            }

            public async Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId)
            {
                var CompanyToDelet = await _SD_NemoDbContext.EmployeeAttendances.FirstOrDefaultAsync(x => x.Id == guidEmployeeAttendanceId);
                var result = _SD_NemoDbContext.EmployeeAttendances.Remove(CompanyToDelet);
                await _SD_NemoDbContext.SaveChangesAsync();
                return true;
            }
        
    }

}
