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
    public class InitialSetupStep: BaseClass
    {
        [Key]
        public Guid SetupStepId { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }
        public string StepName { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedOn { get; set; }
        public DateTime LastUpdated { get; set; }
        public Guid UpdatedBy { get; set; }

        //public InitialSetupStatus SetupStatus { get; set; } // Navigation property
    }
}
