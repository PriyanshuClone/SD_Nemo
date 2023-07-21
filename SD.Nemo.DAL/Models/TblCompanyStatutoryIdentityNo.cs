using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblCompanyStatutoryIdentityNo
    {
        [Key]
        public Guid GuidCompanyStatutoryIdentityNoId { get; set; }
        public Guid GuidCompanyBranchId { get; set; }
        public string TCompanyPanNo { get; set; } = null!;
        public string? TCompanyCinNo { get; set; }
        public string? TCompanyPfNo { get; set; }
        public string? TCompanyEsiNo { get; set; }
        public string? TCompanyTanNo { get; set; }
        public string? TCompanyTdsCircle { get; set; }
        public string? TCompanyAoCode { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblCompanyInfo GuidCompanyBranch { get; set; } = null!;
    }
}
