using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class AnnualComponents : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("AnnualComponentsId")]
        public Guid AnnualComponentsId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid? UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear? UtilityFinancialYear { get; set; }
        public int? Month { get; set; }

        public decimal?  Amount  { get; set; }

    public Guid PayHeadId { get; set; }    

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public virtual CompanyBranch CompanyBranch { get; set; }

        //public decimal? Bonus { get; set; }
        //public decimal? PujaBonus { get; set; }
        //public decimal? LeaveEncashment { get; set; }
        //public decimal? Mediclaim { get; set; }
        //public decimal? InterestOnLoan { get; set; }
        //public decimal? VehicleRunningMaintenance { get; set; }

        //public int? BonusMonth { get; set; }
        //public int? PujaBonusMonth { get; set; }
        //public int? LeaveEncashmentMonth { get; set; }
        //public int? MediclaimMonth { get; set; }
        //public int? InterestOnLoanMonth { get; set; }

        //public int? VehicleRunningMaintenanceMonth { get; set; }


        public string? Statust { get; set; }

    }
}
