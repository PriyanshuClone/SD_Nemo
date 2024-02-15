using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeCtc : BaseClass
    {
        //public TblEmployeeCtc()
        //{
        //    TblEmployeeCtcDetails = new HashSet<EmployeeCtcDetail>();
        //}

        [Key]
        public Guid GuidEmployeeCtcId { get; set; }
        public Guid? GuidPayHeadTemplateId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public DateTime DtEffectiveDate { get; set; }
        public decimal? DCtcAmount { get; set; }
        public int NStatus { get; set; }
    //    public DateTime DtRecordInsertedOn { get; set; }
    //    public Guid GuidRecordInsertedBy { get; set; }
    //    public DateTime? DtRecordUpdatedOn { get; set; }
    //    public Guid? GuidRecordUpdatedBy { get; set; }

    //    public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
    //    public virtual PayHeadTemplate? GuidPayHeadTemplate { get; set; }
    //    public virtual ICollection<EmployeeCtcDetail> TblEmployeeCtcDetails { get; set; }
    }
}
