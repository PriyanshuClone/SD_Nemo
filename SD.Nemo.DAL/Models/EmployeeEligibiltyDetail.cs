using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeEligibiltyDetail: BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeEligibiltyDetailId")]
        public Guid EmployeeEligibiltyDetailId { get; set; }
        public decimal? FixedSalary { get; set; }
        public decimal? TotalWorkingDays { get; set; }

        public decimal? BonusRatePercentage { get; set; }

        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid BonusRuleId { get; set; }
        [ForeignKey(nameof(BonusRuleId))]
        public BonusRule BonusRule { get; set; }
        public Guid UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear utilityFinancialYear { get; set; }

        public int Status { get; set; }

    }
}
