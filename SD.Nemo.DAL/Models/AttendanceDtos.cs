using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class AttendanceDtos
    {
        public Guid EmployeeAttendanceDailyDetailId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }

        public bool IsLateIn { get; set; }
        public bool IsEarlyOut { get; set; }
        public int Leaves { get; set; }
        public int SalaryDeductionDays { get; set; }

        public int HalfDays { get; set; }
      


       
      

        //public Guid ShiftID { get; set; }

        //[ForeignKey(nameof(ShiftID))]
        //public virtual Shift Shift { get; set; }

        //public int? LateIn { get; set; }
        //public int? EarlyOut { get; set; }

        //public long InTime { get; set; }

        //public long OutTime { get; set; }

        //public decimal TotalHours { get; set; }
        //public string DayType { get; set; }

        //public string DayStatus { get; set; }

        //public DateTime AttendanceDate { get; set; }
    }
}
