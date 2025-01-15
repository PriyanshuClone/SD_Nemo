using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class BonusCalculationDto
    {
        public Guid BonusCalculationId { get; set; }
        public decimal? FixedSalary { get; set; }
        public decimal? PaidSalary { get; set; }

        public decimal? MinimumWageAmount { get; set; }
        public decimal? MaximumWageCelling { get; set; }
        public decimal? BonusWage { get; set; }
        public decimal? BonusCalculationValue { get; set; }
        public DateTime? Month { get; set; }
        public string? Eligibility { get; set; }

        public Guid EmployeeEligibiltyDetailId { get; set; }
      
        public int Status { get; set; }

    }
}
