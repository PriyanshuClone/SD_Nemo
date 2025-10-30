using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class DailyAttendanceDto
    {
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public string FirstIn { get; set; }
        public string LastOut { get; set; }
        public string TotalHours { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public decimal? ApprovedOvertimeHours { get; set; }
        public int? LateIn { get; set; }
        public int? EarlyOut { get; set; }
        public int HalfDays { get; set; }
        public string? ShiftName { get; set; }
    }
}
