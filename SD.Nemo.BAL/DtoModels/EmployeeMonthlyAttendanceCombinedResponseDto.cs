using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeMonthlyAttendanceCombinedResponseDto
    {
        public List<EmployeeAttendanceFieldDto> EmployeeAttendanceList { get; set; }
        public Dictionary<string, List<EmployeeAttendanceFieldDto>> MonthlyAttendanceData { get; set; }
    }
}

