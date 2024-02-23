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
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ItRentalIncomeId")]
        public Guid Id { get; set; }
        public Guid UtilityFinancialYearId { get; set; }

        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear UtilityFinancialYear { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid ItHomeLoanRepaymentId { get; set; }

        [ForeignKey(nameof(ItHomeLoanRepaymentId))]
        public ItHomeLoanRepayment ItHomeLoanRepayment { get; set; }
        public string Address { get; set; } = null!;
        public string AnnualRentRecd { get; set; } = null!;
        public decimal MunicipalTaxesPaid { get; set; }
        public decimal StandardDeductionRate { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual ItHomeLoanRepayment GuidItHomeLoanRepayment { get; set; } = null!;
        //public virtual TblUtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
    }
}
