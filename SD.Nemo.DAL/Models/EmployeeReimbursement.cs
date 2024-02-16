using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
<<<<<<<< HEAD:SD.Nemo.BAL/DtoModels/EmployeeReimbursementRequestDto.cs
    public class EmployeeReimbursementRequestDto
    {
========
    public partial class EmployeeReimbursement
    {
        //public TblEmployeeReimbursement()
        //{
        //    TblReimbursementsHeads = new HashSet<TblReimbursementsHead>();
        //}

        [Key]
>>>>>>>> 58688932b2c2dd59d7a5b025392bda72fc0136f5:SD.Nemo.DAL/Models/EmployeeReimbursement.cs
        public Guid GuidEmployeeReimbursementsId { get; set; }
        public Guid GuidReimbursementsHeadId { get; set; }

        [ForeignKey(nameof(GuidReimbursementsHeadId))]
        public ReimbursementsHead TblReimbursementsHead { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public decimal DReimbursementAmount { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
        public string? TBillNo { get; set; }
        public string? TProofImage { get; set; }
<<<<<<<< HEAD:SD.Nemo.BAL/DtoModels/EmployeeReimbursementRequestDto.cs
========

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual ICollection<TblReimbursementsHead> TblReimbursementsHeads { get; set; }
    }
}
