using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class OverTimeMonthlyDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("OverTimeMonthlyDetailID")]
        public Guid OverTimeMonthlyDetailID { get; set; }

        public Guid EmployeeID { get; set; }

        [ForeignKey(nameof(EmployeeID))]
        public virtual EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string? AttendanceMonth { get; set; }
        public string? AttendanceYear { get; set; }

        public Guid BranchOTSettingID { get; set; }

        [ForeignKey(nameof(BranchOTSettingID))]
        public virtual BranchOvertimeSetting BranchOvertimeSetting { get; set; }

        public decimal TotalOTHoursInMonth { get; set; }
        public decimal TotalWeekofOTHoursInMonth { get; set; }
        public decimal ProvidedTotalOTHoursInMonth { get; set; }
        public decimal ProvidedTotalWeekofOTHoursInMonth { get; set; }

        public List<OvertimeDailyDetail> DailyDetails { get; set; } = new();


    }
}
