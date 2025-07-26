using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SD.Nemo.DAL.Models
{
    public class Weeklyoff : BaseClass
    {
        [Key]
        public Guid weeklyoffId { get; set; }
        public Guid AttendenceModuleId { get; set; }
        [ForeignKey(nameof(AttendenceModuleId))]
        public TblAttendenceModuleSetup AttendenceModuleSetups { get; set; }
        public string WeeklyOffDay { get; set; }
        public string test27 { get; set; }
    }
}
