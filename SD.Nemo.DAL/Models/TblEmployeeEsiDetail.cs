using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeEsiDetail
    {
        [Key]
        public Guid GuidEmployeeEsiDetailsId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidPayHeadDeductionId { get; set; }
        public DateTime DtEmployeeEsiEffectiveDate { get; set; }
        public bool BIncludeEsiEmployerContributionInCtcOverruleCompanyValue { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblPayHeadDeduction GuidPayHeadDeduction { get; set; } = null!;
    }
}
