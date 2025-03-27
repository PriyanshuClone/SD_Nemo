using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SD.Nemo.DAL.Models
{
    public class Weeklyoff: BaseClass
    {
        [Key]
        public int weeklyoffId { get; set; }
        public int AttendenceModuleId { get; set; }
        [ForeignKey(nameof(AttendenceModuleId))]
        public TblAttendenceModuleSetup AttendenceModuleSetups { get; set; }
        public string WeeklyOffDay { get; set; }
    }
}
