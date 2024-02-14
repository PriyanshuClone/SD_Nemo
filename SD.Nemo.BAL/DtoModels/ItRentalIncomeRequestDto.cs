using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ItRentalIncomeRequestDto
    {
        public Guid GuidItRentalIncomeId { get; set; }
        public Guid GuidUtilityFinancialYearId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid GuidItHomeLoanRepaymentId { get; set; }
        public string TAddress { get; set; } = null!;
        public string AnnualRentRecd { get; set; } = null!;
        public decimal? DMunicipalTaxesPaid { get; set; }
        public decimal? DStandardDeductionRate { get; set; }
    }
}
