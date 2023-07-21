using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEsirule
    {
        [Key]
        public Guid GuidEsiRulesId { get; set; }
        public Guid GuidCompanyBranchId { get; set; }
        public Guid GuidCompanyId { get; set; }
        public DateTime DtEsiEffectiveDate { get; set; }
        public string TEsiDeductionCycle { get; set; } = null!;
        public decimal DEsiEmployeeContributionRate { get; set; }
        public decimal DEsiEmployerContributionRate { get; set; }
        public string? TEsiSalaryBasis { get; set; }
        public decimal? DEsiSalaryLimit { get; set; }
        public bool BIncludeEmployerContributionInCtc { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblCompanyInfo GuidCompany { get; set; } = null!;
        public virtual TblCompanyBranch GuidCompanyBranch { get; set; } = null!;
    }
}
