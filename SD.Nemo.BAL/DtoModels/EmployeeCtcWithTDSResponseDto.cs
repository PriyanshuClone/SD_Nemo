using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeCtcWithTDSResponseDto
    {
        public Guid EmployeeCtcId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal? CtcAmount { get; set; }
        public decimal? MonthlyCtcAmount { get; set; }

        public decimal? PreviousCtcAmount { get; set; }
        public decimal? IncrementPercentage { get; set; }
    }
}
