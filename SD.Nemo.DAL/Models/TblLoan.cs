using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblLoan
    {
        public TblLoan()
        {
            TblEmployeeLoanPayments = new HashSet<TblEmployeeLoanPayment>();
        }

        [Key]
        public Guid GuidLoanId { get; set; }
        public string? TLoanName { get; set; }
        [Precision(18, 2)]
        public decimal? DPerquisitesRate { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual ICollection<TblEmployeeLoanPayment> TblEmployeeLoanPayments { get; set; }
    }
}
