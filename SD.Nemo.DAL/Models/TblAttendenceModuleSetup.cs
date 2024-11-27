using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class TblAttendenceModuleSetup:BaseClass
    {

        [Key]
        public int AttendenceModuleId { get; set; }
        public string WorkWeekStart { get; set; }
        public string WorkWeekEnd { get; set; }
        public int FlexibleWeeklyOff { get; set; }
        public virtual ICollection<Weeklyoff> Weeklyoffs { get; set; }
    }
}
