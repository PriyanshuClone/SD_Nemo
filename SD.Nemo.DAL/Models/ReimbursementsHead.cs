using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class ReimbursementsHead : BaseClass
    {
        [Key]
        public Guid GuidReimbursementsHeadId { get; set; }
        //public Guid GuidEmployeeReimbursementsId { get; set; }
        public string TReimbursementHeadName { get; set; } = null!;
        public string? TReimbursementDisplayName { get; set; }
        public decimal DMaximumReimbursableAmount { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual TblEmployeeReimbursement GuidEmployeeReimbursements { get; set; } = null!;
    }
}
