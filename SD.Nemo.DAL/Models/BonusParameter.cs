using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class BonusParameter: BaseClass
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
        public DateTime? EffectiveDate { get; set; }
        public int Status { get; set; }
    }
}
