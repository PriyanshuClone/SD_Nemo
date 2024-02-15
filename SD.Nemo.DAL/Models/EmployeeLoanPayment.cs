using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Models;
using System;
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
        public Guid Id { get; set; }
        //public Guid EmployeeLoanPayementId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public decimal LoanAmount { get; set; }
        public int LoanTenure { get; set; }
        //[Precision(18, 2)]
        public decimal? InstallmentAmount { get; set; }

        //public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public Guid LoanId { get; set; }
        //[Precision(18, 2)]
        [ForeignKey(nameof(LoanId))]
        public  Loan Loan { get; set; } 
        //public virtual ICollection<TblEmployeeLoanRecovery> TblEmployeeLoanRecoveries { get; set; }
    }
}
