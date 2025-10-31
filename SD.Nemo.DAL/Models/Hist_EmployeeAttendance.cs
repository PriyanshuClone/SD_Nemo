using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class Hist_EmployeeAttendance: BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeAttendanceId")]
        public Guid EmployeeAttendanceId { get; set; }
        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid? LeaveYearId { get; set; }
        [ForeignKey(nameof(LeaveYearId))]
        public LeaveYear? LeaveYear { get; set; }
        public string? AttendanceMonth { get; set; }
        public string? AttendanceYear { get; set; }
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
        public DateTime ArchivedOn { get; set; } = DateTime.UtcNow;


        [NotMapped]
        public string TableName { get; set; }
    }
}
