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
    public class InitialSetupStatus: BaseClass
    {
        [Key]
        public Guid InitialSetupStatusID { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }
        public bool IsSetupComplete { get; set; }
        public DateTime? CompletedOn { get; set; }
        public DateTime LastUpdated { get; set; }
        public Guid UpdatedBy { get; set; }
        //public ICollection<InitialSetupStep> Steps { get; set; } // Navigation property
    }
}
