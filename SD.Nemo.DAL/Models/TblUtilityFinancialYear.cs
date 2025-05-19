using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblUtilityFinancialYear : BaseClass
    {
        //public TblUtilityFinancialYear()
        //{
        //    TblItHomeLoanRepayments = new HashSet<ItHomeLoanRepayment>();
        //    TblItHouseRents = new HashSet<ItHouseRent>();
        //    TblItInvestmentAmounts = new HashSet<TblItInvestmentAmount>();
        //    TblItOtherSourcesOfIncomeAmounts = new HashSet<TblItOtherSourcesOfIncomeAmount>();
        //    TblItPreviousEmployments = new HashSet<TblItPreviousEmployment>();
        //    TblItRentalIncomes = new HashSet<ItRentalIncome>();
        //}

        [Key]
        public Guid GuidUtilityFinancialYearId { get; set; }
        public DateTime DtFinancialYearStarts { get; set; }
        public DateTime DtFinancialYearEnds { get; set; }

        //public virtual ICollection<ItHomeLoanRepayment> TblItHomeLoanRepayments { get; set; }
        //public virtual ICollection<ItHouseRent> TblItHouseRents { get; set; }
        //public virtual ICollection<TblItInvestmentAmount> TblItInvestmentAmounts { get; set; }
        //public virtual ICollection<TblItOtherSourcesOfIncomeAmount> TblItOtherSourcesOfIncomeAmounts { get; set; }
        //public virtual ICollection<TblItPreviousEmployment> TblItPreviousEmployments { get; set; }
        //public virtual ICollection<ItRentalIncome> TblItRentalIncomes { get; set; }
    }
}
