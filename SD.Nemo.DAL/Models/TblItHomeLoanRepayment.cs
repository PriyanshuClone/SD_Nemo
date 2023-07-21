using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblItHomeLoanRepayment
    {
        public TblItHomeLoanRepayment()
        {
            TblItRentalIncomes = new HashSet<TblItRentalIncome>();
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

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual TblUtilityFinancialYear GuidUtilityFinancialYear { get; set; } = null!;
        public virtual ICollection<TblItRentalIncome> TblItRentalIncomes { get; set; }
    }
}
