using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class UtilityFinancialYear
    {
        //public TblUtilityFinancialYear()
        //{
        //    TblItHomeLoanRepayments = new HashSet<TblItHomeLoanRepayment>();
        //    TblItHouseRents = new HashSet<TblItHouseRent>();
        //    TblItInvestmentAmounts = new HashSet<TblItInvestmentAmount>();
        //    TblItOtherSourcesOfIncomeAmounts = new HashSet<TblItOtherSourcesOfIncomeAmount>();
        //    TblItPreviousEmployments = new HashSet<TblItPreviousEmployment>();
        //    TblItRentalIncomes = new HashSet<TblItRentalIncome>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("UtilityFinancialYearId")]
        public Guid Id { get; set; }
        public DateTime FinancialYearStarts { get; set; }
        public DateTime FinancialYearEnds { get; set; }
        public int Status { get; set; }

        //public virtual ICollection<TblItHomeLoanRepayment> TblItHomeLoanRepayments { get; set; }
        //public virtual ICollection<TblItHouseRent> TblItHouseRents { get; set; }
        //public virtual ICollection<TblItInvestmentAmount> TblItInvestmentAmounts { get; set; }
        //public virtual ICollection<TblItOtherSourcesOfIncomeAmount> TblItOtherSourcesOfIncomeAmounts { get; set; }
        //public virtual ICollection<TblItPreviousEmployment> TblItPreviousEmployments { get; set; }
        //public virtual ICollection<TblItRentalIncome> TblItRentalIncomes { get; set; }
    }
}
