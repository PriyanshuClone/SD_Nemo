using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class PayHead : BaseClass
    {
        //public TblPayHead()
        //{
        //    InverseGuidPayHeadIdToCalculatePercentOnNavigation = new HashSet<TblPayHead>();
        //    TblEmployeeCtcDetails = new HashSet<TblEmployeeCtcDetail>();
        //    TblPayHeadTemplateDetails = new HashSet<TblPayHeadTemplateDetail>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[Column("PayHeadId")]
        public Guid PayHeadId { get; set; }
        public string PayHeadName { get; set; } = null!;
        public string? PayHeadDisplayName { get; set; }
        public string PayHeadFrequency { get; set; } = null!;
        public string PayHeadCalculationBasedOnFixedOrPercent { get; set; } = null!;
        public decimal? PayHeadPercent { get; set; }
        public Guid? GuidPayHeadIdToCalculatePercentOn { get; set; }
        public bool? CalculatePercentOnCtc { get; set; }
        public decimal? PayHeadAmount { get; set; }
        public string PayHeadType { get; set; } = null!;
        public int Status { get; set; }

        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual TblPayHead? GuidPayHeadIdToCalculatePercentOnNavigation { get; set; }
        //public virtual ICollection<TblPayHead> InverseGuidPayHeadIdToCalculatePercentOnNavigation { get; set; }
        //public virtual ICollection<TblEmployeeCtcDetail> TblEmployeeCtcDetails { get; set; }
        //public virtual ICollection<TblPayHeadTemplateDetail> TblPayHeadTemplateDetails { get; set; }
    }
}
