using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblLabourWelfare
    {
        [Key]
        public Guid GuidLabourWelfareId { get; set; }
        public Guid GuidCompanyBranchId { get; set; }
        public Guid GuidLocationId { get; set; }
        public decimal DLabourWelfareEmployeeContribution { get; set; }
        public decimal DLabourWelfareEmployerContribution { get; set; }
        public string TLabourWelfareDeductionCycle { get; set; } = null!;
        public string TLabourWelfareStatus { get; set; } = null!;
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblCompanyBranch GuidCompanyBranch { get; set; } = null!;
        public virtual TblMasterLocation GuidLocation { get; set; } = null!;
    }
}
