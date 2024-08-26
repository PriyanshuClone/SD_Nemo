using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeePfDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeePfDetailsId")]
        public Guid Id { get; set; }
        //public Guid EmployeePfDetailsId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        //public Guid PayHeadDeductionId { get; set; }
        //[ForeignKey(nameof(PayHeadDeductionId))]
        //public PayHeadDeduction PayHeadDeduction { get; set; }
        public bool EmployeePfApplicable { get; set; }
        public string? EmployeePfEffectiveDate { get; set; }
        public bool? IncludeEdliInCtcOverruleCompanyValue { get; set; }
        public bool? IncludePfAdminChargesInCtcOverruleCompanyValue { get; set; }
        public bool? IncludePfEmployerContributionInCtcOverruleCompanyValue { get; set; }
        public string? PfCalculationOn { get; set; }
        public string? PfOverridableEmployee  { get; set; }
        public string? EmployerContributionCalculate  { get; set; }
        public string? EmployeeContributionCalculate { get; set; }

        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual PayHeadDeduction GuidPayHeadDeduction { get; set; } = null!;
    }
}
