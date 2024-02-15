using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.Design;

namespace SD_Nemo_API.Data
{
    public partial class Esirule : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EsiRulesId")]
        public Guid Id { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }
        public Guid CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; }

        public DateTime EsiEffectiveDate { get; set; }
        public string EsiDeductionCycle { get; set; } = null!;
        public decimal EsiEmployeeContributionRate { get; set; }
        public decimal EsiEmployerContributionRate { get; set; }
        public string? EsiSalaryBasis { get; set; }
        public decimal? EsiSalaryLimit { get; set; }
        public bool IncludeEmployerContributionInCtc { get; set; }
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual Company GuidCompany { get; set; } = null!;
        //public virtual CompanyBranch GuidCompanyBranch { get; set; } = null!;
    }
}
