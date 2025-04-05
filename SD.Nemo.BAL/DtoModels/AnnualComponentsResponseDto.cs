using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class AnnualComponentsResponseDto
    {
        public Guid AnnualComponentsId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid? UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear? UtilityFinancialYear { get; set; }
        public decimal? Bonus { get; set; }
        public decimal? PujaBonus { get; set; }
        public decimal? LeaveEncashment { get; set; }
        public decimal? Mediclaim { get; set; }
        public decimal? InterestOnLoan { get; set; }
        public decimal? VehicleRunningMaintenance { get; set; }

        public int? BonusMonth { get; set; }
        public int? PujaBonusMonth { get; set; }
        public int? LeaveEncashmentMonth { get; set; }
        public int? MediclaimMonth { get; set; }
        public int? InterestOnLoanMonth { get; set; }

        public int? VehicleRunningMaintenanceMonth { get; set; }


        public string? Statust { get; set; }
    }
}
