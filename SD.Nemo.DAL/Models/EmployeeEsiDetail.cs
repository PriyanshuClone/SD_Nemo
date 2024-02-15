using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeEsiDetail : BaseClass
    {
        [Key]
        public Guid GuidEmployeeEsiDetailsId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidPayHeadDeductionId { get; set; }
        public DateTime DtEmployeeEsiEffectiveDate { get; set; }
        public bool BIncludeEsiEmployerContributionInCtcOverruleCompanyValue { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual PayHeadDeduction GuidPayHeadDeduction { get; set; } = null!;
    }
}
