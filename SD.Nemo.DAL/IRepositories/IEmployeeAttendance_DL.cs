using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IEmployeeAttendance_DL
    {
        Task<EmployeeAttendance> CreateEmployeeAttendance(EmployeeAttendance employeeAttendances);
        List<EmployeeAttendance> EmployeeAttendanceListByMonth(string Month);
        Task<EmployeeAttendance> EmployeeAttendanceByEmployeeIdMonthAndYear(Guid EmployeeID, string month, string Year);

        Task<EmployeeAttendance> EmployeeAttendanceById(Guid guidEmployeeAttendanceId);

        Task<List<EmployeeAttendance>> EmployeeAttendanceUpdate(List<EmployeeAttendance> employeeAttendances);

        Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId);

        //  Task<Dictionary<string, List<EmployeeAttendance>>> GetMonthlyEmployeeAttendanceAsync();
        Task<Dictionary<string, List<EmployeeAttendance>>> GetMonthlyEmployeeAttendanceAsync();

        Task<List<string>> GetStaticLeaveTypesAsync();

        Task<Guid?> GetEmployeeCtcIdByEmployeeIdAsync(Guid employeeId);
        Task<Guid?> GetPayHeadIdByNameAsync(string payHeadName);
        Task InsertCtcDetailAsync(EmployeeCtcDetail detail);

        Task<List<EmployeeCtcDetail>> GetCtcDetailsByEmployeeIdAsync(Guid employeeId);

        Task<EmployeeAttendance> CreateEmployeeAttendanceAsync(EmployeeAttendance employeeAttendance);

        Task InsertEmployeeLeaveAsync(TblLeaveTypeMaster leave);
             Task<Dictionary<string, List<EmployeeAttendance>>> GetMonthlyEmployeeAttendanceAndctc();
        Task<LeaveApply> CreateLeaveApply(LeaveApply leaveApply);
        Task<List<TblLeaveTypeMaster>> GetAllLeaveTypes();

        Task DeleteLeaveAppliesByAttendanceId(Guid employeeAttendanceId);

    }
}
