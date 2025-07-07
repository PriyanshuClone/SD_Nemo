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
    public class BonusDisbursement : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BonusDisbursementId")]
        public Guid BonusDisbursementId { get; set; }

        public Guid UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear utilityFinancialYear { get; set; }

        public Guid BonusFreezingId { get; set; }
        [ForeignKey(nameof(BonusFreezingId))]
        public BonusFreezing BonusFreezing { get; set; }
        public Guid CompanyBranchID { get; set; }

        [ForeignKey(nameof(CompanyBranchID))]
        public virtual CompanyBranch CompanyBranch { get; set; }

        public Guid? DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; }


        public Guid? DesignationId { get; set; }
        [ForeignKey(nameof(DesignationId))]
        public Designation Designation { get; set; }

        public string? DisbursementMonth { get; set; }

        public decimal? DisbursementAmount { get; set; }

    }
}
