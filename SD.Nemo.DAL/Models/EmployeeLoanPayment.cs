using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using SD.Nemo.DAL.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeLoanPayment : BaseClass
    {
        //public TblEmployeeLoanPayment()
        //{
        //    TblEmployeeLoanRecoveries = new HashSet<TblEmployeeLoanRecovery>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeLoanPayementId")]
        public Guid EmployeeLoanPaymentId { get; set; }
       
        public decimal LoanAmount { get; set; }
        public decimal? InterestAmount { get; set; }
        public string? DeductFromSalary { get; set; }

        public decimal InstallmentAmount { get; set; }

        public int LoanTenure { get; set; }
        //[Precision(18, 2)]
        public DateTime? DateofPayment { get; set; }
        public DateTime? EMIStartdate { get; set; }
        public DateTime? EMIEnddate { get; set; }
        public decimal? Balance { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid LoanId { get; set; }
        //[Precision(18, 2)]
        [ForeignKey(nameof(LoanId))]
        public Loan Loan { get; set; }
        public string EMICalculationBasis { get; set; }

        public string? LoanStatus { get; set; }

        //public virtual Loan Loans { get; set; }
        //public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual ICollection<EmployeeLoanDue> EmployeeLoanDues { get; set; }

    }
}
