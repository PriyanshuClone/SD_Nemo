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
    public class EmployeeLoanRequest :BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeLoanRequestId")]
        public Guid EmployeeLoanRequestId { get; set; }

        public decimal LoanAmount { get; set; }
        public decimal? InterestAmount { get; set; }
        public string? DeductFromSalary { get; set; }

        public decimal InstallmentAmount { get; set; }

        public int LoanTenure { get; set; }
        public DateTime? DateofPayment { get; set; }
        public DateTime? EMIStartdate { get; set; }
        public DateTime? EMIEnddate { get; set; }
        public decimal? Balance { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid LoanId { get; set; }
        [ForeignKey(nameof(LoanId))]
        public Loan Loan { get; set; }
        public string EMICalculationBasis { get; set; }
        public string? Remarks { get; set; }
        public string? RequestStatus { get; set; }


    }
}
