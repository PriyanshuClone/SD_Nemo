using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeLoanRecovery
    {
        [Key]
        public Guid GuidEmployeeLoanRecoveryId { get; set; }
        public Guid GuidEmployeeLoanPayementId { get; set; }
        public Guid GuidPayHeadDeductionId { get; set; }
        public DateTime DtDateOfReceipt { get; set; }
        public decimal? DInstallmentDue { get; set; }
        public decimal DAmountRecovered { get; set; }

        //public virtual TblEmployeeLoanPayment GuidEmployeeLoanPayement { get; set; } = null!;
        //public virtual TblPayHeadDeduction GuidPayHeadDeduction { get; set; } = null!;
    }
}
