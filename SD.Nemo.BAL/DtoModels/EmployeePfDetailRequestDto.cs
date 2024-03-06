using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeePfDetailRequestDto
    {
        public Guid EmployeePfDetailsId { get; set; }
        public Guid EmployeeId { get; set; }
        //public Guid PayHeadDeductionId { get; set; }
        public bool EmployeePfApplicable { get; set; }
        public DateTime? EmployeePfEffectiveDate { get; set; }
        public bool? IncludeEdliInCtcOverruleCompanyValue { get; set; }
        public bool? IncludePfAdminChargesInCtcOverruleCompanyValue { get; set; }
        public bool? IncludePfEmployerContributionInCtcOverruleCompanyValue { get; set; }
        public int Status { get; set; }
    }
}
