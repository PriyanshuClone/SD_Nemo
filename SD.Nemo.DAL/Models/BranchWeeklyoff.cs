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
    public class BranchWeeklyoff : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BranchWeeklyoffId")]
        public Guid BranchWeeklyoffId { get; set; }
        public Guid BranchID { get; set; }
        [ForeignKey(nameof(BranchID))]
        public CompanyBranch companyBranchs { get; set; }
        public string WeeklyOffDay { get; set; }
        public bool? isWeeklyOffDayOverridableAtShiftLevel { get; set; }

    }
}
