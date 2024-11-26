using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SD.Nemo.DAL.Models
{
    public class Weeklyoff
    {
        [Key]
        public int weeklyoffId { get; set; }
        public int AttendenceModuleId { get; set; }
        [ForeignKey(nameof(AttendenceModuleId))]
        public TblAttendenceModuleSetup AttendenceModuleSetups { get; set; }
        public string WeeklyOffDay { get; set; }
    }
}
