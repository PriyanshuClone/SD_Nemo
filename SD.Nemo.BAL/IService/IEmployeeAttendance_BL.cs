using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IEmployeeAttendance_BL
    {

        Task<EmployeeAttendanceResponseDto> CreateEmployeeAttendance(EmployeeAttendanceDto UserForEmployeeattendance);

        List<EmployeeAttendanceDto> EmployeeAttendanceList();

        Task<EmployeeAttendanceDto> EmployeeAttendanceById(Guid guidEmployeeAttendanceId);

        Task<EmployeeAttendanceResponseDto> EmployeeAttendanceUpdate(EmployeeAttendanceDto UserForEmployeeattendance);

        Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId);

    }
}
