using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IEmployeeAttendance_BL
    {

        Task<EmployeeAttendanceResponseDto> CreateEmployeeAttendance(EmployeeAttendanceListDto UserForEmployeeattendance);

        List<EmployeeAttendanceFieldDto> EmployeeAttendanceListByMonth(string Month);

        Task<EmployeeAttendanceFieldDto> EmployeeAttendanceById(Guid guidEmployeeAttendanceId);

        Task<EmployeeAttendanceResponseDto> EmployeeAttendanceUpdate(EmployeeAttendanceListDto UserForEmployeeattendance);

        Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId);
        // Task<Dictionary<string, List<EmployeeAttendance>>> GetMonthlyEmployeeAttendanceAsync();

        Task<Dictionary<string, List<EmployeeAttendanceFieldDto>>> GetMonthlyEmployeeAttendanceAsync();

        Task<List<string>> GetLeaveTypesAsync();

        Task<string> InsertCtcDetailsAsync(CtcInsertRequestDto request);

        Task<List<CtcDetailResponseDto>> GetCtcDetailsAsync(Guid employeeId);

        Task<EmployeeAttendanceResponseDto> CreateEmployeesAttendance(List<EmployeeCtcAndAttendanceDto> employeeCtcAndAttendanceList);

        Task<Dictionary<string, List<EmployeeAttendancesFieldDto>>> GetMonthlyEmployeeAttendancesAsync();

        Task<tblLeaveApplyResponseDto> CreateDynamicLeaveApply(EmployeeAttendanceListDto obj_EmployeeAttendanceListDto);

        Task ArchiveOldAttendancesAsync();

        Task<List<Hist_Employeemovement>> GetAllHist_EmployeeMovement();
        Task<List<Hist_EmployeeAttendance>> GetAllHist_EmployeeAttendence();
        Task<List<Hist_EmployeeAttendance>> GetAllEmployeeHistoryAttendance();
        Task<List<Hist_Employeemovement>> GetAllEmployeeMovementHistory();
    }
}
