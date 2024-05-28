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
        Task<List<EmployeeAttendance>> CreateEmployeeAttendance(List<EmployeeAttendance> employeeAttendances);
        List<EmployeeAttendance> EmployeeAttendanceList();
        Task<EmployeeAttendance> EmployeeAttendanceById(Guid guidEmployeeAttendanceId);

        Task<List<EmployeeAttendance>> EmployeeAttendanceUpdate(List<EmployeeAttendance> employeeAttendances);

        Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId);
    }
}
