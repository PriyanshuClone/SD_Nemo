using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeAttendanceFieldDto
    {
        public Guid EmployeeAttendanceId { get; set; }
        public Guid UtilityFinancialYearId { get; set; }

        public string? AttendanceYear { get; set; }

        public string? AttendanceMonth { get; set; }
        public decimal? WorkingDays { get; set; }

        public decimal? PresentDays { get; set; }
        public decimal? AbsentDays { get; set; }
        public decimal? Holidays { get; set; }
        public decimal? WeekOffDays { get; set; }
        public decimal? CompOffDays { get; set; }
        public decimal? LeavesAvailed { get; set; }
        public decimal? ArrearDays { get; set; }
        public decimal? NormalDayOvertime { get; set; }
        public decimal? WeekOfDayOvetime { get; set; }
        public decimal? TotalDaysPayable { get; set; }

        public int Status { get; set; }
        public Guid EmployeeId { get; set; }
        public string? AttendanceSourceEntry { get; set; } = "System";
        public EmployeeBasicDetailRequestDto EmployeeBasicDetailRequest { get; set; }
    }
}
