using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class TDSCalculationResponseDto
    {
        public Guid EmployeeId { get; set; }
        public string Name { get; set; }
        public string EmployeeCode { get; set; }
        public decimal? MonthlySalary { get; set; }
        public decimal? AnnualSalary { get; set; }
        public decimal? TaxableIncome { get; set; }
        public decimal? AnnualTax { get; set; }
        public decimal? MonthlyTax { get; set; }
        public List<TDSCalculationScheduleDto> TDSSchedules { get; set; }
    }
}
