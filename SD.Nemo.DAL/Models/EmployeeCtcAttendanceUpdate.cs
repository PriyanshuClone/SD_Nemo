using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeCtcAttendanceUpdate
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string AttendanceMonth { get; set; }
        public string AttendanceYear { get; set; }

        public List<EmployeeAttendance> EmployeeAttendances { get; set; }
        public List<EmployeeCtcDetail> EmployeeCtcDetails { get; set; }
    }
}
