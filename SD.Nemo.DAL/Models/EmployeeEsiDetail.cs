using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeEsiDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid GuidEmployeeEsiDetailId { get; set; }
        public Guid GuidEmployeeId { get; set; }

        [ForeignKey(nameof(GuidEmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid GuidPayHeadDeductionId { get; set; }

        [ForeignKey(nameof(GuidPayHeadDeductionId))]
        public PayHeadDeduction PayHeadDeduction { get; set; }
        public DateTime DtEmployeeEsiEffectiveDate { get; set; }
        public bool BIncludeEsiEmployerContributionInCtcOverruleCompanyValue { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual PayHeadDeduction GuidPayHeadDeduction { get; set; } = null!;
    }
}
