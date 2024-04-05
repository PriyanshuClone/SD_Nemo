using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadCommonDto
    {
        // payhead table.............................x..................x....................x
        public Guid PayHeadId { get; set; }
        public string PayHeadName { get; set; } = null!;
        public string? PayHeadDisplayName { get; set; }
        public string PayHeadType { get; set; } = null!;
        public string PayHeadFrequency { get; set; } = null!;
        public string? EligibilityMaxSalaryLimit { get; set; }
        public string? EligibilityMinSalaryLimit { get; set; }
        public string? MinSalaryAmt { get; set; }
        public string? MaxSalaryAmt { get; set; }
        public string? PayHeadMaxAmount { get; set; }
        public string? IsIncludeInCTC { get; set; }
        public string? IsOverrideAtCompanyLevel { get; set; }
        public string PayHeadMaxSalaryAmountAsPerCompany { get; set; } = null!;

        public string? IsOverrideAtEmployeeLevel { get; set; }
        public string? PayHeadMaxSalaryAmountEmployee { get; set; }

        public Guid PayHeadGroupId { get; set; }

        public int Status { get; set; }


        // payheadtemplate......................x.....................x......................x

        public Guid PayHeadDetailId { get; set; }
        public string PayHeadCalculationBasedOnFixedOrPercent { get; set; } = null!;
        public string PayHeadValue { get; set; } = null!;
        public Guid CustomFormulaId { get; set; }
        public Guid? GuidPayHeadIdToCalculatePercentOn { get; set; }
        //public Guid PayHeadId { get; set; }
        //public int Status { get; set; }

        //...........x..........................x...................................x.......................................x.....................x.....................x.....x












        // payheadtemplate detail...................x...................x..................x
        //  public Guid PayHeadTemplateDetailsId { get; set; }

        //public Guid PayHeadTemplateId { get; set; }
        //public Guid PayHeadId { get; set; }
        //public int Status { get; set; }

    }
}
