using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public  class UtilityFinancialYear : BaseClass

    {
        
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("UtilityFinancialYearId")]
        public Guid UtilityFinancialYearId { get; set; }

        public Guid? CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company? Company { get; set; }
        public string FinancialYearStarts { get; set; }
        public string FinancialYearEnds { get; set; }
        public int Status { get; set; }

        public virtual ICollection<EmployeeleaveDetail> EmployeeleaveDetails { get; set; }
        //public virtual ICollection<TblItHouseRent> TblItHouseRents { get; set; }
        //public virtual ICollection<TblItInvestmentAmount> TblItInvestmentAmounts { get; set; }
        //public virtual ICollection<TblItOtherSourcesOfIncomeAmount> TblItOtherSourcesOfIncomeAmounts { get; set; }
        //public virtual ICollection<TblItPreviousEmployment> TblItPreviousEmployments { get; set; }
        //public virtual ICollection<TblItRentalIncome> TblItRentalIncomes { get; set; }
    }
}
