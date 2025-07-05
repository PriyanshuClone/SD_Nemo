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
    public class BonusRule : BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BonusRuleId")]
        public Guid Id { get; set; }

        public decimal BonusRuleLimit { get; set; }
        public DateTime? EffectiveDate { get; set; }


        public Guid CompanyBranchID { get; set; }

        [ForeignKey(nameof(CompanyBranchID))]
        public virtual CompanyBranch CompanyBranch { get; set; }

        public Guid? MinimumWagesCategoryId { get; set; }

        [ForeignKey(nameof(MinimumWagesCategoryId))]
        public virtual MinimumWagesCategory MinimumWagesCategory { get; set; }


        public Guid? DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; }


        public Guid? DesignationId { get; set; }
        [ForeignKey(nameof(DesignationId))]
        public Designation Designation { get; set; }

        public Guid? BonusParameterId { get; set; }
        [ForeignKey(nameof(BonusParameterId))]
        public BonusParameter BonusParameter { get; set; }


        public Guid? PayHeadId { get; set; }

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }

        public decimal? EligbiltyMaxSalaryLimit { get; set; }
        public decimal? BonusCalculationCelling { get; set; }

        public decimal? MinimumWorkingDays { get; set; }


        public int Status { get; set; }

    }
}
