using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeAttendanceDto
    {
        [Key]

        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }
        //[ForeignKey(nameof(EmployeeId))]
        //public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string? AttendanceMonth { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int Holidays { get; set; }
        public int WeekOffDays { get; set; }
        public int CompOffDays { get; set; }
        public int? LeavesAvailed { get; set; }
        public int ArrearDays { get; set; }
        public int TotalDaysPayable { get; set; }
        public int Statu { get; set; }
    }
}
