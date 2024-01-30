using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeLoanRecoveryDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeLoanPayementId { get; set; }

        //[ForeignKey(nameof(EmployeeLoanPayementId))]
        //public EmployeeLoanPayment EmployeeLoanPayment { get; set; }
        public Guid PayHeadDeductionId { get; set; }

        //[ForeignKey(nameof(PayHeadDeductionId))]
        //public PayHeadDeduction PayHeadDeduction { get; set; }
        public DateTime DateOfReceipt { get; set; }
        public decimal? InstallmentDue { get; set; }
        public decimal AmountRecovered { get; set; }
    }
}
