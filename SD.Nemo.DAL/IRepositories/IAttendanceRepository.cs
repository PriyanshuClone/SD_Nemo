using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IAttendanceRepository
    {
        Task<Guid?> GetEmployeeIdFromUserId(string userId);
        Task<bool> SaveAttendanceListAsync(List<EmployeeAttendance> attendanceEntities);
        Task<List<CompanyBiometricCheckDto>> GetCompaniesWithSalaryProcessTodayAsync();


    }
}
