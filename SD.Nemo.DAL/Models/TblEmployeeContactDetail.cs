using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeContactDetail
    {
        public TblEmployeeContactDetail()
        {
            TblCompanyBranches = new HashSet<TblCompanyBranch>();
            TblEmployeeBasicDetails = new HashSet<TblEmployeeBasicDetail>();
        }

        [Key]
        public Guid GuidEmployeeContactDetailsId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public string? TWorkEmailId { get; set; }
        public string? TPersonalEmailId { get; set; }
        public string? TPrimaryMobileNo { get; set; }
        public string TSecondaryMobileNo { get; set; } = null!;
        public string? TWorkPhoneNo { get; set; }
        public int NExtensionNo { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual ICollection<TblCompanyBranch> TblCompanyBranches { get; set; }
        public virtual ICollection<TblEmployeeBasicDetail> TblEmployeeBasicDetails { get; set; }
    }
}
