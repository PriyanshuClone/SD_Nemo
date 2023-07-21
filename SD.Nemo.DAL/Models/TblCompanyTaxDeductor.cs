using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblCompanyTaxDeductor
    {
        [Key]
        public Guid GuidCompanyTaxDeductorId { get; set; }
        public string TTaxDeductorName { get; set; } = null!;
        public string TTaxDeductorFatherName { get; set; } = null!;
        public string? TTaxDeductorDesignation { get; set; }
        public string? TTaxDeductorMobileNo { get; set; }
        public string? TTaxDeductorEmailId { get; set; }
        public Guid? GuidDeductorEmployeeId { get; set; }
        public Guid? GuidCompanyBranchId { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblCompanyBranch? GuidCompanyBranch { get; set; }
        public virtual TblEmployeeBasicDetail? GuidDeductorEmployee { get; set; }
    }
}
