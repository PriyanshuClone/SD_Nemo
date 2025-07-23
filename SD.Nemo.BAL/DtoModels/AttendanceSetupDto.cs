using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class AttendanceSetupDto
    {
        public Guid AttendenceModuleId { get; set; }
        public string WorkWeekStart { get; set; }
        public string WorkWeekEnd { get; set; }
        public int FlexibleWeeklyOff { get; set; }
        public Guid BranchId { get; set; }
        public List<string> WeeklyOffDays { get; set; }
    }
    public class AttendancebranchSetupDto
    {
        public Guid AttendenceModuleId { get; set; }
        public string WorkWeekStart { get; set; }
        public string WorkWeekEnd { get; set; }
        public int FlexibleWeeklyOff { get; set; }
        public Guid BranchId { get; set; }
        public string BranchName { get; set; }

        public List<string> WeeklyOffDays { get; set; }
    }

}
