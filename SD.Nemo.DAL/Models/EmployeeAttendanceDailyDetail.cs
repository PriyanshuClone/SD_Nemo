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
    public class EmployeeAttendanceDailyDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeAttendanceDailyDetailId")]
        public Guid EmployeeAttendanceDailyDetailId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail EmployeeBasicDetails { get; set; }

        public Guid ShiftID { get; set; }

        [ForeignKey(nameof(ShiftID))]
        public virtual Shift Shift { get; set; }

        public int? LateIn { get; set; }
        public int? EarlyOut { get; set; }
        public int HalfDays { get; set; }


        public long InTime { get; set; }

        public long OutTime { get; set; }

        public decimal TotalHours { get; set; }
        public string DayType { get; set; }

        public string DayStatus { get; set; }

        public DateTime AttendanceDate { get; set; }




    }
}
