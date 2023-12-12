using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeAttendance
    {
        [Key]
        public Guid GuidEmployeeAttendanceId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public string? AttendanceMonth { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int Holidays { get; set; }
        public int WeekOffDays { get; set; }
        public int CompOffDays { get; set; }
        public int? LeavesAvailed { get; set; }
    }
}
