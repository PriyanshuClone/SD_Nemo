using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeLoanPayment
    {
        //public TblEmployeeLoanPayment()
        //{
        //    TblEmployeeLoanRecoveries = new HashSet<TblEmployeeLoanRecovery>();
        //}

        [Key]
        public Guid GuidEmployeeLoanPayementId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public Guid GuidLoanId { get; set; }
        [Precision(18, 2)]
        public decimal DLoanAmount { get; set; }
        public int NLoanTenure { get; set; }
        [Precision(18, 2)]
        public decimal? DInstallmentAmount { get; set; }

        //public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
        [ForeignKey("GuidLoanId")]
        public virtual TblLoan GuidLoan { get; set; } = null!;
        //public virtual ICollection<TblEmployeeLoanRecovery> TblEmployeeLoanRecoveries { get; set; }
    }
}
