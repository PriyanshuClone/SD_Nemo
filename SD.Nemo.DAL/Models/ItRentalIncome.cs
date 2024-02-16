using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class ItRentalIncome : BaseClass
    {
        [Key]
        public Guid GuidItRentalIncomeId { get; set; }
        public Guid GuidUtilityFinancialYearId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid GuidItHomeLoanRepaymentId { get; set; }

        [ForeignKey(nameof(GuidItHomeLoanRepaymentId))]
        public ItHomeLoanRepayment ItHomeLoanRepayment { get; set; }
        public string TAddress { get; set; } = null!;
        public string AnnualRentRecd { get; set; } = null!;
        public decimal? DMunicipalTaxesPaid { get; set; }
        public decimal? DStandardDeductionRate { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual ItHomeLoanRepayment GuidItHomeLoanRepayment { get; set; } = null!;
        //public virtual TblUtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
