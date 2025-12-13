using System;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeAttendanceDailyDetailResponseDto
    {
        public Guid EmployeeAttendanceDailyDetailId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid ShiftID { get; set; }
        public int? LateIn { get; set; }
        public int? EarlyOut { get; set; }
        public int HalfDays { get; set; }
        
        // Converted from epoch to local timezone
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        
        public decimal TotalHours { get; set; }
        public string DayType { get; set; }
        public string DayStatus { get; set; }
        public DateTime AttendanceDate { get; set; }
    }
}

