using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class InitialSetupStepDto
    {
        public Guid SetupStepId { get; set; }
        public Guid CompanyBranchId { get; set; }
        public string StepName { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedOn { get; set; }
        public DateTime LastUpdated { get; set; }
        public Guid UpdatedBy { get; set; }
    }
}
