using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeEligibiltyDetailDto
    {
        public Guid EmployeeEligibiltyDetailId { get; set; }
        public decimal? FixedSalary { get; set; }
        public decimal? TotalWorkingDays { get; set; }

        public decimal? BonusRatePercentage { get; set; }

        public Guid EmployeeId { get; set; }


        public Guid BonusRuleId { get; set; }
       
        public Guid UtilityFinancialYearId { get; set; }

        public int? StartYear { get; set; }
        public string? StartMonth { get; set; }
        public int? EndYear { get; set; }
        public string? EndMonth { get; set; }


        public int Status { get; set; }

    }
}
