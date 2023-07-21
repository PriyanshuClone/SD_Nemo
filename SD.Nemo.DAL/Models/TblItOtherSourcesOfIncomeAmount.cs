using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblItOtherSourcesOfIncomeAmount
    {
        [Key]
        public Guid GuidItOtherSourcesOfIncomeAmountId { get; set; }
        public Guid GuidUtilityFinancialYearId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidItOtherSourcesOfIncomeHeadId { get; set; }
        public decimal DOtheSourcesOfIncomeDeclaredAmount { get; set; }
        public decimal? DOtheSourcesOfIncomeActualAmount { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblItOtherSourcesOfIncomeHead GuidItOtherSourcesOfIncomeHead { get; set; } = null!;
        public virtual TblUtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
