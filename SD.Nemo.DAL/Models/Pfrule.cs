using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class Pfrule : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PfRulesId")]
        public Guid Id { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }
        public Guid CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; }
        public string PfEffectiveDate { get; set; }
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
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual CompanyBranch? GuidCompanyBranch { get; set; }
    }
}
