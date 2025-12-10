using System;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalarySummaryDto
    {
        public Guid SalarySummaryId { get; set; }
        public string Month { get; set; }
        public string SalaryYear { get; set; }
        public decimal TotalFixedSalaryAmount { get; set; }
        public decimal TotalGrossSalary { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal TotalNetSalary { get; set; }
        public decimal TotalEarnedSalaryAmount { get; set; }
        public int TotalEmployeesProcessed { get; set; }
        public DateTime PayRunDate { get; set; }
    }
}
