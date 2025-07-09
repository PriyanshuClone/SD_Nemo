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
    public class BonusFreezing :BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BonusFreezingId")]
        public Guid BonusFreezingId { get; set; }
        public int? TotalEmpoyees { get; set; }
        public decimal? TotalCTC { get; set; }

        public decimal? TotalCalculatedBonus { get; set; }
        public DateTime? BonusPayRunDate { get; set; }
        public DateTime? FreezeDate { get; set; }


        public Guid CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        public Guid UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear utilityFinancialYear { get; set; }
        public string? StartMonth { get; set; }

        public string? EndMonth { get; set; }
        public string? DisbursementMonth { get; set; }


        public int Status { get; set; }
    }
}
