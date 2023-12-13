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
        Task<EmployeeAttendance> CreateEmployeeAttendance(EmployeeAttendance employeeAttendance);
        List<EmployeeAttendance> EmployeeAttendanceList();
        Task<EmployeeAttendance> EmployeeAttendanceById(Guid guidEmployeeAttendanceId);

        Task<EmployeeAttendance> EmployeeAttendanceUpdate(EmployeeAttendance employeeAttendance);

        Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId);
    }
}
