using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeePfDetail
    {
        [Key]
        public Guid GuidEmployeePfDetailsId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidPayHeadDeductionId { get; set; }
        public bool BEmployeePfApplicable { get; set; }
        public DateTime? DtEmployeePfEffectiveDate { get; set; }
        public bool? BIncludeEdliInCtcOverruleCompanyValue { get; set; }
        public bool? BIncludePfAdminChargesInCtcOverruleCompanyValue { get; set; }
        public bool? BIncludePfEmployerContributionInCtcOverruleCompanyValue { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblPayHeadDeduction GuidPayHeadDeduction { get; set; } = null!;
    }
}
