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
        public Guid Id { get; set; }
        //public Guid LoanId { get; set; }
        public string? LoanName { get; set; }
        //[Precision(18, 2)]
        public decimal? PerquisitesRate { get; set; }
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual ICollection<TblEmployeeLoanPayment> TblEmployeeLoanPayments { get; set; }
    }
}
