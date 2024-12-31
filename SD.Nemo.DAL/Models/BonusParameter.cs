using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Org.BouncyCastle.Utilities;

namespace SD.Nemo.DAL.Models
{
    public class BonusParameter
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BonusParameterId")]
        public Guid BonusParameterId { get; set; }

        public decimal? MinimumBonusPercentage { get; set; }
        public decimal? MaximumBonusPercentage { get; set; }
        public decimal? EligbiltyMaxSalaryLimit { get; set; }
        public decimal? BonusCalculationCelling { get; set; }

        public decimal? MinimumWorkingDays { get; set; }

        public Guid? UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear utilityFinancialYear { get; set; }
        public int Status { get; set; }
    }
}
