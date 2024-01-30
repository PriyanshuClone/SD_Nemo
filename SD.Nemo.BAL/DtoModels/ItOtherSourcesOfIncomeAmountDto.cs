using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ItOtherSourcesOfIncomeAmountDto
    {
        public Guid Id { get; set; }
        //public Guid ItOtherSourcesOfIncomeAmountId { get; set; }
        public Guid UtilityFinancialYearId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid ItOtherSourcesOfIncomeHeadId { get; set; }
      
        public decimal DOtheSourcesOfIncomeDeclaredAmount { get; set; }
        public decimal? DOtheSourcesOfIncomeActualAmount { get; set; }

    }
}
