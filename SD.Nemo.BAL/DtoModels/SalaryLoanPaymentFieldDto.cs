using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryLoanPaymentFieldDto
    {
        public Guid EmployeeLoanPaymentId { get; set; }

        public decimal LoanAmount { get; set; }
        public decimal InstallmentAmount { get; set; }
        public DateTime? EMIStartdate { get; set; }
        public DateTime? EMIEnddate { get; set; }
        public decimal? Balance { get; set; }


        public Guid LoanId { get; set; }
        public Loan Loan { get; set; }

        public string? LoanStatus { get; set; }

        //EmployeeLoanDue

        public ICollection<EmployeeLoanDueFieldDto> EmployeeLoanDueFieldDtos { get; set; }
    }
}
