using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeEsiDetailRequestDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid PayHeadDeductionId { get; set; }
        public string EmployeeEsiEffectiveDate { get; set; }
        public bool IncludeEsiEmployerContributionInCtcOverruleCompanyValue { get; set; }
    }
}