using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeAttendance : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeAttendanceId")]
        public Guid EmployeeAttendanceId { get; set; }

        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string? AttendanceMonth { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int Holidays { get; set; }
        public int WeekOffDays { get; set; }
        public int CompOffDays { get; set; }
        public int? LeavesAvailed { get; set; }
        public int ArrearDays { get; set; }
        public int TotalDaysPayable { get; set; }
        public int Statu {  get; set; }
    }
}
