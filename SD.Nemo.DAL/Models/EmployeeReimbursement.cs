using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeReimbursement : BaseClass
    {
        public EmployeeReimbursement()
        {
            TblReimbursementsHeads = new HashSet<ReimbursementsHead>();
        }

        [Key]
        public Guid GuidEmployeeReimbursementsId { get; set; }
        public Guid GuidReimbursementsHeadId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public decimal DReimbursementAmount { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
        public string? TBillNo { get; set; }
        public string? TProofImage { get; set; }

        public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual ICollection<ReimbursementsHead> TblReimbursementsHeads { get; set; }
    }
}
