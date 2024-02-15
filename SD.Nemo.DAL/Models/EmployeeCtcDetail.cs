using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeCtcDetail : BaseClass
    {
        [Key]
        public Guid GuidCtcDetailsId { get; set; }
        public Guid GuidEmployeeCtcId { get; set; }
        public Guid GuidPayHeadId { get; set; }
        public decimal DPayHeadAmount { get; set; }
        public int NStatus { get; set; }
    //    public DateTime DtRecordInsertedOn { get; set; }
    //    public Guid GuidRecordInsertedBy { get; set; }
    //    public DateTime? DtRecordUpdatedOn { get; set; }
    //    public Guid? GuidRecordUpdatedBy { get; set; }

    //    public virtual TblEmployeeCtc GuidEmployeeCtc { get; set; } = null!;
    //    public virtual PayHead GuidPayHead { get; set; } = null!;
    }
}
