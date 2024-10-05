using SD.Nemo.DAL.Models;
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


        public string DateOfReceipt { get; set; }
        public string? ModeOfPayment { get; set; }

        public decimal AmountRecovered { get; set; }
        public string? InstrumentTransactionNo { get; set; }
        public string? TransactionSource { get; set; }

        public string? Remarks { get; set; }

        public Guid EmployeeLoanDueId { get; set; }

        public EmployeeLoanDue EmployeeLoanDue { get; set; }
    }
}
