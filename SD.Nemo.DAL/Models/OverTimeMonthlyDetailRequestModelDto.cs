using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class OverTimeMonthlyDetailRequestModelDto
    {
        public Guid OverTimeMonthlyDetailID { get; set; }
        public Guid EmployeeID { get; set; }
        public string? AttendanceMonth { get; set; }
        public string? AttendanceYear { get; set; }
        public Guid BranchOTSettingID { get; set; }
        public decimal TotalOTHoursInMonth { get; set; }
        public decimal TotalWeekofOTHoursInMonth { get; set; }
        public decimal ProvidedTotalOTHoursInMonth { get; set; }
        public decimal ProvidedTotalWeekofOTHoursInMonth { get; set; }

        public List<OvertimeDailyDetailRequestModelDto> DailyDetails { get; set; } = new();
    }
}
