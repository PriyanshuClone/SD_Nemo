using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class BranchProbationSettingDto
    {
        public Guid BranchProbationSettingId { get; set; }
        public Guid CompanyBranchId { get; set; }
        public int ProbationPeriodDays { get; set; }
        public bool IsProbationMandatory { get; set; }
    }

}
