using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class LabourWelfare : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("LabourWelfareId")]
        public Guid Id { get; set; }
        //public Guid LabourWelfareId { get; set; }
        public Guid CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public virtual Company Company { get; set; }
        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public virtual CompanyBranch CompanyBranch { get; set; }
        //public Guid GuidLocationId { get; set; }
        public decimal LabourWelfareEmployeeContribution  { get; set; }
        public decimal LabourWelfareEmployerContribution { get; set; }
        public string LabourWelfareDeductionCycle { get; set; } = null!;
        public string LabourWelfareStatus { get; set; } = null!;
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual CompanyBranch GuidCompanyBranch { get; set; } = null!;
        //public virtual TblMasterLocation GuidLocation { get; set; } = null!;
    }
}
