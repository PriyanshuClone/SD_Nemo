using SD.Nemo.BAL.DtoModels;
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

    }
}
