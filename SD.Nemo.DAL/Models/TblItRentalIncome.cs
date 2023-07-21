using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblItRentalIncome
    {
        [Key]
        public Guid GuidItRentalIncomeId { get; set; }
        public Guid GuidUtilityFinancialYearId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidItHomeLoanRepaymentId { get; set; }
        public string TAddress { get; set; } = null!;
        public string AnnualRentRecd { get; set; } = null!;
        public decimal? DMunicipalTaxesPaid { get; set; }
        public decimal? DStandardDeductionRate { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblItHomeLoanRepayment GuidItHomeLoanRepayment { get; set; } = null!;
        public virtual TblUtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
