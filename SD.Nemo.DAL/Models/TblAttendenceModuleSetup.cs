using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class TblAttendenceModuleSetup : BaseClass
    {

        [Key]
        public Guid AttendenceModuleId { get; set; }
        public string WorkWeekStart { get; set; }
        public string WorkWeekEnd { get; set; }
        public int FlexibleWeeklyOff { get; set; }
        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }


        public virtual ICollection<Weeklyoff> Weeklyoffs { get; set; }


    }
}
