using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeReimbursement : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeReimbursementId")]
        public Guid Id { get; set; }
        public Guid ReimbursementsHeadId { get; set; }

        [ForeignKey(nameof(ReimbursementsHeadId))]
        public ReimbursementsHead ReimbursementsHead { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public decimal ReimbursementAmount { get; set; }
        public int Status { get; set; }
        //public string RecordInsertedOn { get; set; }
        //public Guid RecordInsertedBy { get; set; }
        //public string RecordUpdatedOn { get; set; }
        //public Guid RecordUpdatedBy { get; set; }
        public string BillNo { get; set; }
        public string ProofImage { get; set; }
    }
}
