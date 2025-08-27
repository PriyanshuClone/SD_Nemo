using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class Shift : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ShiftID")]
        public Guid ShiftID { get; set; }

        public string ShiftName { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string StartTimeGracePeriod { get; set; }
        public string EndTimeGracePeriod { get; set; }
        public string WorkDuration { get; set; }
        public string HalfDayDuration { get; set; }
        public string MaximumBreakDuration { get; set; }
        public string MaximumNumberOfBreak { get; set; }
        public string AutoClockOut { get; set; }
        public decimal ThresholdHours { get; set; }
        public bool EarlyEntryIncl { get; set; }

        public string ShiftStartDays { get; set; }
        public string ShiftEndDays { get; set; }
        public string NoOFEmployeesInShift { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        public virtual ICollection<ShiftAllocation> ShiftAllocations { get; set; }



    }
}
