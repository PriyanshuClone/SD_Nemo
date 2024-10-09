using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeLoanRecovery : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeLoanRecoveryId")]
        public Guid EmployeeLoanRecoveryId { get; set; }
       
      
        public string? DateOfReceipt { get; set; }
        public string? ModeOfPayment { get; set; }

        public decimal? AmountRecovered { get; set; }


        public string? InstrumentTransactionNo { get; set; }
        public string? TransactionSource { get; set; }

        public string? Remarks { get; set; }
        public Guid EmployeeLoanDueId { get; set; }


        [ForeignKey(nameof(EmployeeLoanDueId))]
        public EmployeeLoanDue EmployeeLoanDue { get; set; }


        //public virtual TblEmployeeLoanPayment GuidEmployeeLoanPayement { get; set; } = null!;
        //public virtual TblPayHeadDeduction GuidPayHeadDeduction { get; set; } = null!;
    }
}
