using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class InitialSetupStatusDto
    {
        public Guid InitialSetupStatusID { get; set; }
        public Guid CompanyBranchId { get; set; }
        public bool IsSetupComplete { get; set; }
        public DateTime? CompletedOn { get; set; }
        public DateTime LastUpdated { get; set; }
        public Guid UpdatedBy { get; set; }
    }
}
