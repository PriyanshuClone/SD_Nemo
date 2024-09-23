using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class Loan : BaseClass
    {
        //public TblLoan()
        //{
        //    TblEmployeeLoanPayments = new HashSet<TblEmployeeLoanPayment>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("LoanId")]
        public Guid LoanId { get; set; }
        //public Guid LoanId { get; set; }
        public string? LoanName { get; set; }

        public string? InterestType { get; set; }

        public decimal? InterestRate { get; set; }

        //[Precision(18, 2)]
        public decimal? PerquisitesRate { get; set; }
        public Guid PayHeadId { get; set; }

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }
        public int Status { get; set; }
        
        //public virtual ICollection<TblEmployeeLoanPayment> TblEmployeeLoanPayments { get; set; }
    }
}
