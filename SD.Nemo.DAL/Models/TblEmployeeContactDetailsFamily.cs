using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeContactDetailsFamily
    {
        [Key]
        public Guid GuidEmployeeContactDetailsFamilyId { get; set; }
        public Guid GuidEmployeeFamilyDetailId { get; set; }
        public string? TWorkEmailId { get; set; }
        public string? TPersonalEmailId { get; set; }
        public string TPrimaryMobileNo { get; set; } = null!;
        public string? TSecondaryMobileNo { get; set; }
        public string? TWorkPhoneNo { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
        public bool? BIsEmergencyContact { get; set; }

        public virtual TblEmployeeFamilyDetail GuidEmployeeFamilyDetail { get; set; } = null!;
    }
}
