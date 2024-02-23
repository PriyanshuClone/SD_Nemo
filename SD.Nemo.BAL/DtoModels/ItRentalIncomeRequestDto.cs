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
        public Guid Id { get; set; }
        public Guid UtilityFinancialYearId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid ItHomeLoanRepaymentId { get; set; }
        public string Address { get; set; } = null!;
        public string AnnualRentRecd { get; set; } = null!;
        public decimal MunicipalTaxesPaid { get; set; }
        public decimal StandardDeductionRate { get; set; }
    }
}
