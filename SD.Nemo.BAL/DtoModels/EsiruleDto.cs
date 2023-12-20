using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EsiruleDto
    {
        public Guid Id { get; set; }

        public Guid CompanyBranchId { get; set; }
        public Guid CompanyId { get; set; }
        //public DateTime DtEsiEffectiveDate { get; set; }
        public string EsiDeductionCycle { get; set; } = null!;
        public decimal EsiEmployeeContributionRate { get; set; }
        public decimal EsiEmployerContributionRate { get; set; }
        public string? EsiSalaryBasis { get; set; }
        public decimal? EsiSalaryLimit { get; set; }
        public bool IncludeEmployerContributionInCtc { get; set; }
        public int Status { get; set; }
    }
}
