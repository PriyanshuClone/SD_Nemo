using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeePfDetailDto
    {

        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
       // public Guid PayHeadDeductionId { get; set; }
       
        public bool EmployeePfApplicable { get; set; }
        public string? EmployeePfEffectiveDate { get; set; }
        public bool? IncludeEdliInCtcOverruleCompanyValue { get; set; }
        public bool? IncludePfAdminChargesInCtcOverruleCompanyValue { get; set; }
        public bool? IncludePfEmployerContributionInCtcOverruleCompanyValue { get; set; }
        public string? PfCalculationOn { get; set; }
        public string? PfOverridableEmployee { get; set; }
        public string? EmployerContributionCalculate { get; set; }
        public string? EmployeeContributionCalculate { get; set; }

        public int Status { get; set; }


    }


    public class EmployeePfbulkDetailDto
    {
        public List<EmployeePfDetailDto> EmployeePfDetailDtos { get; set; } = new();
    }
}
