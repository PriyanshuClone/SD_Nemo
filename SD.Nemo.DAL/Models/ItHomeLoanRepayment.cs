using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class ItHomeLoanRepayment : BaseClass
    {
        public ItHomeLoanRepayment()
        {
            TblItRentalIncomes = new HashSet<ItRentalIncome>();
        }

        [Key]
        public Guid GuidItHomeLoanRepaymentId { get; set; }
        public Guid GuidUtilityFinancialYearId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public decimal? DDeclaredPrincipalPaid { get; set; }
        public decimal? DActualPrincipalPaid { get; set; }
        public decimal DDeclaredInterestPaid { get; set; }
        public decimal? DActualInterestPaid { get; set; }
        public string TLenderName { get; set; } = null!;
        public string TLenderPan { get; set; } = null!;
        public bool BIsPropertySelfOccupied { get; set; }

        public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual UtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
        public virtual ICollection<ItRentalIncome> TblItRentalIncomes { get; set; }
    }
}
