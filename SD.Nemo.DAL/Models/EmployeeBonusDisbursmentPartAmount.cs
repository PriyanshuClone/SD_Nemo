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
    public class EmployeeBonusDisbursmentPartAmount : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeBonusDisbursmentPartAmountID")]
        public Guid EmployeeBonusDisbursmentPartAmountID { get; set; }

        public Guid EmployeeBonusDisbursmentDetailID { get; set; }
        [ForeignKey(nameof(EmployeeBonusDisbursmentDetailID))]
        public EmployeeBonusDisbursmentDetail  EmployeeBonusDisbursmentDetail { get; set; }

      
        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear utilityFinancialYear { get; set; }


        public string? DisbursementMonth { get; set; }

        public decimal? DisbursementPartAmount { get; set; }

    }
}
