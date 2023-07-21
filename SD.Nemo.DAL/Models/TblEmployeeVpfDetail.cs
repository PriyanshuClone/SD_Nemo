using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeVpfDetail
    {
        [Key]
        public Guid GuidEmployeeVpfDetailsId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidPayHeadDeductionId { get; set; }
        public DateTime DtEmployeeVpfEffectiveDate { get; set; }
        public string TEmployeeVpfFixedOrPercent { get; set; } = null!;
        public decimal? DEmployeeVpfAmount { get; set; }
        public decimal? DEmployeeVpfPercent { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblPayHeadDeduction GuidPayHeadDeduction { get; set; } = null!;
    }
}
