using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeTDSHeaderDto
    {
        public Guid EmployeeTDSHeaderID { get; set; }
        public Guid EmployeeID { get; set; }

        public string EmployeeName { get; set; }   
        public string EmployeeCode { get; set; }
        public string? DepartmentName { get; set; }


        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal MonthlySalary { get; set; }
        public decimal AnnualSalary { get; set; }
        public decimal ActualAnnualEarning { get; set; }
        public decimal TaxableIncome { get; set; }
        public decimal TotalTax { get; set; }
        public decimal MonthlyTax { get; set; }
        public decimal BalanceTaxAmount { get; set; }
        public int Status { get; set; }
        public Guid UtilityFinancialYearId { get; set; }
        public List<EmployeeTDSScheduleDto> Schedules { get; set; }

    }
}
