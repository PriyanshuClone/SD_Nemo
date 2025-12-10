using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;
using Microsoft.EntityFrameworkCore;

namespace SD.Nemo.DAL.Models
{
    [Index(nameof(ShiftName), IsUnique = true)]
    public class Shift : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ShiftID")]
        public Guid ShiftID { get; set; }

        [Column("ShiftName")]
        public string ShiftName { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public TimeSpan StartTimeGracePeriod { get; set; }
        public TimeSpan EndTimeGracePeriod { get; set; }
        public TimeSpan WorkDuration { get; set; }
        public TimeSpan HalfDayDuration { get; set; }
        public TimeSpan MaximumBreakDuration { get; set; }
        public int MaximumNumberOfBreak { get; set; }
        public bool AutoClockOut { get; set; }
        public decimal ThresholdHours { get; set; }
        public bool EarlyEntryIncl { get; set; }

        public string ShiftStartDays { get; set; }
        public string ShiftEndDays { get; set; }
        public int NoOFEmployeesInShift { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        public virtual ICollection<ShiftAllocation> ShiftAllocations { get; set; }
        public virtual ICollection<ShiftWeeklyoff> ShiftWeeklyoffs { get; set; } = new List<ShiftWeeklyoff>();



    }
}
