using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class BonusCalculation: BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BonusCalculationId")]
        public Guid BonusCalculationId { get; set; }
        public decimal? FixedSalary  { get; set; }
        public decimal? PaidSalary { get; set; }

        public decimal? MinimumWageAmount { get; set; }
        public decimal? MaximumWageCelling { get; set; }
        public decimal? BonusWage { get; set; }
        public decimal? BonusCalculationValue { get; set; }
        public DateTime? Month { get; set; }
        public string? Eligibility { get; set; }

        public Guid EmployeeEligibiltyDetailId { get; set; }
        [ForeignKey(nameof(EmployeeEligibiltyDetailId))]
        public EmployeeEligibiltyDetail EmployeeEligibiltyDetail { get; set; }

       
        public int Status { get; set; }
    }
}
