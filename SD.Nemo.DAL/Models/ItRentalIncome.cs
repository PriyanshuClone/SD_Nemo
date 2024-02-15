using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class ItRentalIncome : BaseClass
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

        public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual ItHomeLoanRepayment GuidItHomeLoanRepayment { get; set; } = null!;
        public virtual UtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
