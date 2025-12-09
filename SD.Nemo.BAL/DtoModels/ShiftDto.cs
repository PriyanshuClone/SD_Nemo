using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ShiftDto
    {
        public Guid ShiftID { get; set; }

        public string ShiftName { get; set; }
        public string StartTime { get; set; }   // "08:00 AM"
        public string EndTime { get; set; }     // "04:00 PM"
        public string StartTimeGracePeriod { get; set; } // "00:15"
        public string EndTimeGracePeriod { get; set; }   // "00:10"
        public string WorkDuration { get; set; }         // "08:00"
        public string HalfDayDuration { get; set; }      // "04:00"
        public string MaximumBreakDuration { get; set; } // "01:00"
        public int MaximumNumberOfBreak { get; set; }
        public bool AutoClockOut { get; set; }
        public decimal ThresholdHours { get; set; }
        public bool EarlyEntryIncl { get; set; }
        public string ShiftStartDays { get; set; }
        public string ShiftEndDays { get; set; }
        public int NoOFEmployeesInShift { get; set; }
        public int RemainingEmployeesInShift { get; set; }
        public Guid CompanyBranchId { get; set; }

        public List<ShiftWeeklyoffDto> WeeklyOffs { get; set; } = new List<ShiftWeeklyoffDto>();



    }
}
