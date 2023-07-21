using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblPfrule
    {
        [Key]
        public Guid GuidPfRulesId { get; set; }
        public Guid? GuidCompanyBranchId { get; set; }
        public DateTime DtPfEffectiveDate { get; set; }
        public string TPfDeductionCycle { get; set; } = null!;
        public decimal DPfEmployeeContributionRate { get; set; }
        public decimal DPfEmployerContributionRate { get; set; }
        public decimal DPfEmployerPensionRate { get; set; }
        public string TPfSalaryBasis { get; set; } = null!;
        public bool BIncludeEmployerContributionInCtcCompanyValue { get; set; }
        public bool BIncludeEdliInCtcCompanyValue { get; set; }
        public bool BIncludePfAdminChargesInCtcCompanyValue { get; set; }
        public bool BOverridePfEmployeeLevel { get; set; }
        public decimal? DPfsalaryLimit { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblCompanyBranch? GuidCompanyBranch { get; set; }
    }
}
