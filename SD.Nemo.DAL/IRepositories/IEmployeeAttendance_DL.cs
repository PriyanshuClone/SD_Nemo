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

        Task<LeaveTypeMaster> GetLeaveTypeMasterByNameAsync(string leaveTypeName);

        Task<EmployeeleaveDetail> GetEmployeeleaveDetailAsync(Guid employeeId, Guid leaveTypeMasterId, Guid leaveYearId);

        Task InsertEmployeeLeaveDetailAsync(EmployeeleaveDetail leaveDetail);

        Task UpdateEmployeeLeaveDetailAsync(EmployeeleaveDetail leaveDetail);

        Task InsertEmployeeLeaveAsync(LeaveTypeMaster leave);
             Task<Dictionary<string, List<EmployeeAttendance>>> GetMonthlyEmployeeAttendanceAndctc();
        Task<LeaveApply> CreateLeaveApply(LeaveApply leaveApply);
        Task<List<LeaveTypeMaster>> GetAllLeaveTypes();

        Task DeleteLeaveAppliesByAttendanceId(Guid employeeAttendanceId);
        Task<List<EmployeeAttendance>> GetOldEmployeeAttendencesAsync(DateTime cutoffDate);
        Task AddHistoryRecordsAsync(List<Hist_EmployeeAttendance> historyData);
        void RemoveOldAttendences(List<EmployeeAttendance> oldContacts);

        Task<List<EmployeeAttendance>> GetEmployeeAttendancesAsync(List<Guid> employeeIds, string month, string year);
        Task<List<EmployeeCtc>> GetEmployeeCtcsByEmployeeIdsAsync(List<Guid> employeeIds);
        Task<List<EmployeeCtcDetail>> GetEmployeeCtcDetailsByCtcIdsAsync(List<Guid> ctcIds);
        Task<List<EmployeeleaveDetail>> GetEmployeeLeaveDetailsAsync(List<Guid> employeeIds, Guid leaveYearId);
        Task<List<PayHead>> GetAllPayHeadsAsync();
        
        Task AddEmployeeAttendancesAsync(List<EmployeeAttendance> attendances);
        void RemoveEmployeeAttendances(List<EmployeeAttendance> attendances);
        Task AddOrUpdateEmployeeLeaveDetailsAsync(List<EmployeeleaveDetail> leaveDetails);
        Task AddOrUpdateCtcDetailsAsync(List<EmployeeCtcDetail> ctcDetails);
        
        Task AddLeaveAppliesAsync(List<LeaveApply> leaveApplies);
        Task RemoveLeaveAppliesAsync(List<LeaveApply> leaveApplies);
        Task<List<LeaveApply>> GetLeaveAppliesByEmployeeIdsAndDatesAsync(List<Guid> employeeIds, int month, int year);
        
        Task SaveChangesAsync();
        Task<List<Hist_EmployeeAttendance>> GetAllHist_EmployeeAttendence();
        Task<List<Hist_Employeemovement>> GetAllHist_EmployeeMovement();

        Task<List<Hist_EmployeeAttendance>> GetAllEmployeeHistoryAttendance();
        Task<List<Hist_Employeemovement>> GetAllEmployeeMovementHistory();
    }
}
