
//using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeCtcDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid EmployeeCtcDetailId { get; set; }
        public Guid EmployeeCtcId { get; set; }

        [ForeignKey(nameof(EmployeeCtcId))]
        public EmployeeCtc EmployeeCtc { get; set; }
        public Guid PayHeadId { get; set; }
        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal Value { get; set; }
        public int Status { get; set; }
        //    public DateTime DtRecordInsertedOn { get; set; }
        //    public Guid GuidRecordInsertedBy { get; set; }
        //    public DateTime? DtRecordUpdatedOn { get; set; }
        //    public Guid? GuidRecordUpdatedBy { get; set; }

        //    public virtual TblEmployeeCtc GuidEmployeeCtc { get; set; } = null!;
        //    public virtual PayHead GuidPayHead { get; set; } = null!;
    }
}
