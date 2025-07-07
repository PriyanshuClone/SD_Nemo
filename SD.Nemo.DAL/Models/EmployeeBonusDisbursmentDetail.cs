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
    public class EmployeeBonusDisbursmentDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeBonusDisbursmentDetailID")]
        public Guid EmployeeBonusDisbursmentDetailID { get; set; }

        public Guid UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear utilityFinancialYear { get; set; }


        public Guid BonusDisbursementId { get; set; }
        [ForeignKey(nameof(BonusDisbursementId))]
        public BonusDisbursement BonusDisbursement { get; set; }

        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid EmployeeEligibiltyDetailId { get; set; }
        [ForeignKey(nameof(EmployeeEligibiltyDetailId))]
        public EmployeeEligibiltyDetail EmployeeEligibiltyDetail { get; set; }
        public string? DisbursementMonth { get; set; }

        public decimal? DisbursementAmount { get; set; }


    }
}
