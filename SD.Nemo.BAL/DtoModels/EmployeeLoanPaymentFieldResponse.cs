using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeLoanPaymentFieldResponse
    {
        public Guid EmployeeLoanPaymentId { get; set; }

        public decimal LoanAmount { get; set; }
        public decimal InstallmentAmount { get; set; }
        public decimal? InterestAmount { get; set; }
        public string? DeductFromSalary { get; set; }

        public int LoanTenure { get; set; }
        //[Precision(18, 2)]
        public DateTime? DateofPayment { get; set; }
        public DateTime? EMIStartdate { get; set; }
        public DateTime? EMIEnddate { get; set; }
        public decimal? Balance { get; set; }
        public Guid LoanId { get; set; }
        public Loan Loan { get; set; }
        public string EMICalculationBasis { get; set; }

        public string? LoanStatus { get; set; }
        public Guid EmployeeId { get; set; }
        public EmployeeBasicDetailRequestDto EmployeeBasicDetailRequest { get; set; }
        public ICollection<EmployeeLoanDueFieldDto> EmployeeLoanDueFieldDtos { get; set; }

    }
}
