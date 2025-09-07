using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class OvertimeMonthlyDetailModelDto
    {
        public Guid EmployeeID { get; set; }
        public string? EmployeeCode { get; set; }
        public string EmployeeFirstName { get; set; } 
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public string AttendanceMonth { get; set; }
        public string AttendanceYear { get; set; }
        public decimal TotalOTHoursInMonth { get; set; }
        public decimal TotalWeekofOTHoursInMonth { get; set; }
        public decimal ProvidedTotalOTHoursInMonth { get; set; }
        public decimal ProvidedTotalWeekofOTHoursInMonth { get; set; }
        public Guid OverTimeMonthlyDetailID { get; set; }

        public List<OvertimeDailyDetailModelDto> DailyDetails { get; set; } = new();
    }
}
