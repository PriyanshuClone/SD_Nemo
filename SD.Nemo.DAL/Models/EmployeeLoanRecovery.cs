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
        public Guid Id { get; set; }
        public Guid EmployeeLoanPayementId { get; set; }

        [ForeignKey(nameof(EmployeeLoanPayementId))]
        public EmployeeLoanPayment EmployeeLoanPayment { get; set; }
        public Guid PayHeadDeductionId { get; set; }

        [ForeignKey(nameof(PayHeadDeductionId))]
        public PayHeadDeduction PayHeadDeduction { get; set; }
        public string DateOfReceipt { get; set; }
        public decimal? InstallmentDue { get; set; }
        public decimal AmountRecovered { get; set; }

        //public virtual TblEmployeeLoanPayment GuidEmployeeLoanPayement { get; set; } = null!;
        //public virtual TblPayHeadDeduction GuidPayHeadDeduction { get; set; } = null!;
    }
}
