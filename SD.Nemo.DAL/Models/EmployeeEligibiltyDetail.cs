using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeEligibiltyDetail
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

        public Guid BonusParameterId { get; set; }
        [ForeignKey(nameof(BonusParameterId))]
        public BonusParameter BonusParameter { get; set; }

        public Guid? BonusRuleRateId { get; set; }
        [ForeignKey(nameof(BonusRuleRateId))]
        public BonusRuleRate BonusRuleRate { get; set; }
        

        public int Status { get; set; }

    }
}
