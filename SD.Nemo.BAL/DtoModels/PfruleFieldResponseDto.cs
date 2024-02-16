using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PfruleFieldResponseDto
    {
        public Guid Id { get; set; }

        public Guid CompanyBranchId { get; set; }

        public DateTime PfEffectiveDate { get; set; }
        public string PfDeductionCycle { get; set; } = null!;
        public decimal PfEmployeeContributionRate { get; set; }
        public decimal PfEmployerContributionRate { get; set; }
        public decimal PfEmployerPensionRate { get; set; }
        public string PfSalaryBasis { get; set; } = null!;
        public bool IncludeEmployerContributionInCtcCompanyValue { get; set; }
        public bool IncludeEdliInCtcCompanyValue { get; set; }
        public bool IncludePfAdminChargesInCtcCompanyValue { get; set; }
        public bool OverridePfEmployeeLevel { get; set; }
        public decimal? PfsalaryLimit { get; set; }
        public int Status { get; set; }

        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
        //public Guid CompanyBranchId { get; set; }
        public CompanyBranch CompanyBranch { get; set; }


    }
}
