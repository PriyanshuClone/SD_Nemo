using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;
using System.Data;

namespace SD.Nemo.DAL.Models
{
    public class BonusRuleRate : BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BonusRuleRateId")]
        public Guid BonusRuleRateId { get; set; }
        public decimal? BonusRuleRatePercentage { get; set; }

        public Guid? CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public virtual CompanyBranch CompanyBranch { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }
        [ForeignKey(nameof(MinimumWagesCategoryId))]
        public MinimumWagesCategory MinimumWagesCategory { get; set; }
        public Guid? DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; }
        public Guid? DesignationId { get; set; }
        [ForeignKey(nameof(DesignationId))]
        public Designation Designation { get; set; }

        public int Status { get; set; }


    }
}
