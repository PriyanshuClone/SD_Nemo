using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ItPreviousEmploymentFieldResponse
    {

        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }

        public Guid UtilityFinancialYearId { get; set; }

        public UtilityFinancialYear UtilityFinancialYear { get; set; }

        public decimal IncomeAfterExemptions { get; set; }
        public decimal IncomeTaxAmount { get; set; }
        public decimal ProfessionalTaxAmount { get; set; }
        public decimal EmployeePfamount { get; set; }
        public decimal LeaveEncashmentAmountExemptions { get; set; }


    }
}
