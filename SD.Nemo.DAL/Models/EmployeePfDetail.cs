using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeePfDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid EmployeePfDetailsId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid PayHeadDeductionId { get; set; }
        public bool EmployeePfApplicable { get; set; }
        public DateTime? DtEmployeePfEffectiveDate { get; set; }
        public bool? IncludeEdliInCtcOverruleCompanyValue { get; set; }
        public bool? IncludePfAdminChargesInCtcOverruleCompanyValue { get; set; }
        public bool? IncludePfEmployerContributionInCtcOverruleCompanyValue { get; set; }
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual PayHeadDeduction GuidPayHeadDeduction { get; set; } = null!;
    }
}
