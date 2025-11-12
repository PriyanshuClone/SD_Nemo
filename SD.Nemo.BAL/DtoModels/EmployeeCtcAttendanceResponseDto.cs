using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeCtcAttendanceResponseDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string AttendanceMonth { get; set; }
        public string AttendanceYear { get; set; }

        public List<EmployeeAttendanceDto> EmployeeAttendances { get; set; }
        public List<CtcCommon> EmployeeCtcs { get; set; }
    }
}
