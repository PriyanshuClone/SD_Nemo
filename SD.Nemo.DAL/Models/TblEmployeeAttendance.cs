using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeAttendance
    {
        [Key]
        public Guid GuidEmployeeAttendanceId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public string? AttendanceMonth { get; set; }
        public int NPresentDays { get; set; }
        public int NAbsentDays { get; set; }
        public int NHolidays { get; set; }
        public int NWeekOffDays { get; set; }
        public int NCompOffDays { get; set; }
        public int? NLeavesAvailed { get; set; }
    }
}
