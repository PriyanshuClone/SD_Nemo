using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeCtc : BaseClass
    {
        //public TblEmployeeCtc()
        //{ 
        //    TblEmployeeCtcDetails = new HashSet<EmployeeCtcDetail>();
        //}

        [Key]
        public Guid EmployeeCtcId { get; set; }
        public int? SerialNumber { get; set; }

        public Guid? PayHeadTemplateId { get; set; }

        [ForeignKey(nameof(PayHeadTemplateId))]
        public PayHeadTemplate PayHeadTemplate { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public DateTime EffectiveDate { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal? CtcAmount { get; set; }
        public decimal? MonthlyCtcAmount { get; set; }

        public int Status { get; set; }
        //    public DateTime DtRecordInsertedOn { get; set; }
        //    public Guid GuidRecordInsertedBy { get; set; }
        //    public DateTime? DtRecordUpdatedOn { get; set; }
        //    public Guid? GuidRecordUpdatedBy { get; set; }

        //    public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //    public virtual PayHeadTemplate? GuidPayHeadTemplate { get; set; }


       public virtual ICollection<EmployeeCtcDetail> EmployeeCtcDetails { get; set; }
    }
}
