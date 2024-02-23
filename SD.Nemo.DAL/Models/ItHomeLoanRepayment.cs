using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class ItHomeLoanRepayment : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ItHomeLoanRepaymentId")]
        public Guid Id { get; set; }
        public Guid UtilityFinancialYearId { get; set; }

        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear UtilityFinancialYear { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public decimal DeclaredPrincipalPaid { get; set; }
        public decimal ActualPrincipalPaid { get; set; }
        public decimal DeclaredInterestPaid { get; set; }
        public decimal ActualInterestPaid { get; set; }
        public string LenderName { get; set; } = null!;
        public string LenderPan { get; set; } = null!;
        public bool IsPropertySelfOccupied { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual TblUtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
        //public virtual ICollection<TblItRentalIncome> TblItRentalIncomes { get; set; }
    }
}
