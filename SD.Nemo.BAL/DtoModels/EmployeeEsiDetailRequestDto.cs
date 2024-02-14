using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeEsiDetailRequestDto
    {
        public Guid GuidEmployeeEsiDetailId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidPayHeadDeductionId { get; set; }
        public DateTime DtEmployeeEsiEffectiveDate { get; set; }
        public bool BIncludeEsiEmployerContributionInCtcOverruleCompanyValue { get; set; }
    }
}
