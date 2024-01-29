using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ItInvestmentAmountDto
    {

        public Guid Id { get; set; }
        //public Guid ItInvestmentAmountId { get; set; }
        public Guid UtilityFinancialYearId { get; set; }
        public Guid? EmployeeId { get; set; }
        public Guid ItInvestmentOptionsId { get; set; }
      
        public decimal DeclaredInvestmentAmount { get; set; }
        public decimal? ActualInvestmentAmount { get; set; }
        public decimal DeclaredEligibleForDeduction { get; set; }
        public decimal? ActualEligibleForDeduction { get; set; }

    }
}
