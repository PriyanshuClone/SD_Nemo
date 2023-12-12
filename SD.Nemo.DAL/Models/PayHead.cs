using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class PayHead
    {
        //public TblPayHead()
        //{
        //    InverseGuidPayHeadIdToCalculatePercentOnNavigation = new HashSet<TblPayHead>();
        //    TblEmployeeCtcDetails = new HashSet<TblEmployeeCtcDetail>();
        //    TblPayHeadTemplateDetails = new HashSet<TblPayHeadTemplateDetail>();
        //}

        [Key]
        public Guid GuidPayHeadId { get; set; }
        public string TPayHeadName { get; set; } = null!;
        public string? TPayHeadDisplayName { get; set; }
        public string TPayHeadFrequency { get; set; } = null!;
        public string TPayHeadCalculationBasedOnFixedOrPercent { get; set; } = null!;
        public decimal? DPayHeadPercent { get; set; }
        public Guid? GuidPayHeadIdToCalculatePercentOn { get; set; }
        public bool? BCalculatePercentOnCtc { get; set; }
        public decimal? DPayHeadAmount { get; set; }
        public string TPayHeadType { get; set; } = null!;
        public int NStatus { get; set; }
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
