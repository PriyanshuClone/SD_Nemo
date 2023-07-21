using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeCtc
    {
        public TblEmployeeCtc()
        {
            TblEmployeeCtcDetails = new HashSet<TblEmployeeCtcDetail>();
        }

        [Key]
        public Guid GuidEmployeeCtcId { get; set; }
        public Guid? GuidPayHeadTemplateId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public DateTime DtEffectiveDate { get; set; }
        public decimal? DCtcAmount { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblPayHeadTemplate? GuidPayHeadTemplate { get; set; }
        public virtual ICollection<TblEmployeeCtcDetail> TblEmployeeCtcDetails { get; set; }
    }
}
