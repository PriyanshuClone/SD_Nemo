using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LoanCommanDto
    {
        public Guid EmployeeLoanPaymentId { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal InstallmentAmount { get; set; }

        public int LoanTenure { get; set; }
        //[Precision(18, 2)]
        public DateTime? DateofPayment { get; set; }
        public DateTime? EMIStartdate { get; set; }
        public DateTime? EMIEnddate { get; set; }
        public decimal? Balance { get; set; }

        public Guid EmployeeId { get; set; }

        public Guid LoanId { get; set; }
        //[Precision(18, 2)]
        public int? Remarks { get; set; }
        public Guid EmployeeLoanRecoveryId { get; set; }
        //public Guid EmployeeLoanPayementId { get; set; }
        public DateTime DueDate { get; set; }

        public string DateOfReceipt { get; set; }
        public decimal? InstallmentAmountDue { get; set; }
        public decimal AmountRecovered { get; set; }
    }
}
