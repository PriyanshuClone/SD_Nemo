using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class TDSCalculationScheduleDto
    {
        public DateTime MonthAndYear { get; set; }
        public decimal MonthlyIncome { get; set; }
        public decimal TaxDeduction { get; set; }
        public string TDSStatus { get; set; } = "Pending";
        public string Revised { get; set; } = "No";
    }
}
