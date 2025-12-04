using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeCtcAndAttendanceDto
    {
        public Guid EmployeeId { get; set; }


        public string? DesignationName { get; set; }
        public List<CtcPayHeadDto> PayHeads { get; set; }

        public AttendanceDto Attendance { get; set; }


        public List<LeavesTypeRequestsDto> LeaveTypes { get; set; } = new();
    }

    public class CtcPayHeadsDto
    {
        public string PayHeadName { get; set; }
        public decimal Value { get; set; }
    }

    public class AttendanceDto
    {
        public Guid LeaveYearId { get; set; }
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
        public decimal? TotalDaysPayable { get; set; }

        public decimal? NormalDayOvertime { get; set; }
        public decimal? WeekOfDayOvetime { get; set; }
        public int Status { get; set; }
        public string? AttendanceSourceEntry { get; set; } = "System";
    }

    public class LeavesTypeRequestsDto
    {
        public string LeaveTypeName { get; set; } = null!;
        public decimal LeavesAvailed { get; set; }  // Add this property
    }

}
