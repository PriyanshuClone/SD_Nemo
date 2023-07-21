using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblUtilityFinancialYear
    {
        public TblUtilityFinancialYear()
        {
            TblItHomeLoanRepayments = new HashSet<TblItHomeLoanRepayment>();
            TblItHouseRents = new HashSet<TblItHouseRent>();
            TblItInvestmentAmounts = new HashSet<TblItInvestmentAmount>();
            TblItOtherSourcesOfIncomeAmounts = new HashSet<TblItOtherSourcesOfIncomeAmount>();
            TblItPreviousEmployments = new HashSet<TblItPreviousEmployment>();
            TblItRentalIncomes = new HashSet<TblItRentalIncome>();
        }

        [Key]
        public Guid GuidUtilityFinancialYearId { get; set; }
        public DateTime DtFinancialYearStarts { get; set; }
        public DateTime DtFinancialYearEnds { get; set; }

        public virtual ICollection<TblItHomeLoanRepayment> TblItHomeLoanRepayments { get; set; }
        public virtual ICollection<TblItHouseRent> TblItHouseRents { get; set; }
        public virtual ICollection<TblItInvestmentAmount> TblItInvestmentAmounts { get; set; }
        public virtual ICollection<TblItOtherSourcesOfIncomeAmount> TblItOtherSourcesOfIncomeAmounts { get; set; }
        public virtual ICollection<TblItPreviousEmployment> TblItPreviousEmployments { get; set; }
        public virtual ICollection<TblItRentalIncome> TblItRentalIncomes { get; set; }
    }
}
