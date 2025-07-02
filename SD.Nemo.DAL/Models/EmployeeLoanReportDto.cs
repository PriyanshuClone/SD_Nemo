using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeLoanReportDto
    {

        public Guid EmployeeLoanPaymentId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }

        public Guid LoanId { get; set; }
        public string? LoanName { get; set; }

        //public decimal LoanAmount { get; set; }

        public decimal? Balance { get; set; }

        public Guid EmployeeLoanDueId { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? InstallmentAmountDue { get; set; }
        public string? ModeOfPayment { get; set; }

        public decimal? RecoverdAmount { get; set; }

        public string? Remarks { get; set; }

        public string? LoanStatus { get; set; }


        public decimal? OpeningBalance { get; set; }
        public decimal? DeductionThisMonth { get; set; }
        public decimal? ClosingBalance { get; set; }



    }
}
