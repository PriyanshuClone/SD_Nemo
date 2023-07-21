using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeePerquisite
    {
        [Key]
        public Guid GuidPerquisitesCalculationId { get; set; }
        public Guid GuidPerquisitesHeadId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public decimal? DValueOfPerquisitesAsPerRule { get; set; }
        public decimal? DAmountRecoveredFromEmployee { get; set; }
        public decimal? DAmountChargableToTax { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblPerquisitesHead GuidPerquisitesHead { get; set; } = null!;
    }
}
