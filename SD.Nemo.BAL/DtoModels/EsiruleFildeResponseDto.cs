using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EsiruleFildeResponseDto
    {
        public Guid Id { get; set; }

        public DateTime DtEsiEffectiveDate { get; set; }
        public string EsiDeductionCycle { get; set; } = null!;
        public decimal EsiEmployeeContributionRate { get; set; }
        public decimal EsiEmployerContributionRate { get; set; }
        public string? EsiSalaryBasis { get; set; }
        public decimal? EsiSalaryLimit { get; set; }
        public bool IncludeEmployerContributionInCtc { get; set; }
        public string CompanyBranchName { get; set; }
        public string CompanyName { get; set; }

        public int Status { get; set; }
        public Guid CompanyBranchId { get; set; }
        public CompanyBranch CompanyBranch { get; set; }

        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
    }
}
