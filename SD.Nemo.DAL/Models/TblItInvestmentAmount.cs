using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblItInvestmentAmount
    {
        [Key]
        public Guid GuidItInvestmentAmountId { get; set; }
        public Guid GuidUtilityFinancialYearId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidItInvestmentOptionsId { get; set; }
        public decimal DDeclaredInvestmentAmount { get; set; }
        public decimal? DActualInvestmentAmount { get; set; }
        public decimal DDeclaredEligibleForDeduction { get; set; }
        public decimal? DActualEligibleForDeduction { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblItInvestmentOption GuidItInvestmentOptions { get; set; } = null!;
        public virtual TblUtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
