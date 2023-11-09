using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyBranchContactRequestDetailDto
    {

          
        [Key]
        public Guid GuidCompanyBranchContactDetailsId { get; set; }
        public Guid GuidCompanyBranchId { get; set; }
        public string? TBranchContactPerson { get; set; }
        public string? TBranchPrimaryEmailId { get; set; }
        public string? TBranchSecondaryEmailId { get; set; }
        public string TBranchPrimaryMobileNo { get; set; } = null!;
        public string? TBranchSecondaryMobileNo { get; set; }
        public string? TBranchPrimaryPhoneNo { get; set; }
        public string? TBranchSecondaryPhoneNo { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblCompanyBranch GuidCompanyBranch { get; set; } = null!;
    }



}

