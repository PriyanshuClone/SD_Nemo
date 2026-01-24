using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeAttendancesFieldDto
    {
        public Guid EmployeeAttendanceId { get; set; }
        public string AttendanceMonth { get; set; }
        public string AttendanceYear { get; set; }
        public int? WorkingDays { get; set; }
        public int? PresentDays { get; set; }
        public int? AbsentDays { get; set; }
        public int? WeekOffDays { get; set; }
        public int? Holidays { get; set; }
        public int? LeavesAvailed { get; set; }
        public int? TotalDaysPayable { get; set; }
        public int? ArrearDays { get; set; }
        public int? CompOffDays { get; set; }
        public int Statu { get; set; }

        public Guid EmployeeId { get; set; }

        public EmployeeBasicDetailRequestDto EmployeeBasicDetailRequest { get; set; }

        public List<CtcDetailResponseDto> CtcDetails { get; set; }
    }

}
