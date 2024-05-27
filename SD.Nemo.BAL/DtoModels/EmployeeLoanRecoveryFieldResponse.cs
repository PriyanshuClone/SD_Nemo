using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeLoanRecoveryFieldResponse
    {
        public Guid EmployeeLoanRecoveryId { get; set; }
     
        public DateTime DueDate { get; set; }
        public string DateOfReceipt { get; set; }
        public decimal? InstallmentAmountDue { get; set; }
        public decimal AmountRecovered { get; set; }
        public Guid EmployeeLoanPayementId { get; set; }

        public EmployeeLoanPayment EmployeeLoanPayment { get; set; }
    }
}
