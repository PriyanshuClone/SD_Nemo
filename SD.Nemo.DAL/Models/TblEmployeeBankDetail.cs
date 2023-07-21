using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeBankDetail
    {
        [Key]
        public Guid GuidEmployeeBankDetailsId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public int NAccountNumber { get; set; }
        public string TIfsccode { get; set; } = null!;
        public string? TMicrCode { get; set; }
        public string TAccountHolderName { get; set; } = null!;
        public string TBranchName { get; set; } = null!;
        public string? TBranchAddress { get; set; }
        public string TBank { get; set; } = null!;
        public string TAccountType { get; set; } = null!;
        public string TStatus { get; set; } = null!;
        public string? TPaymentType { get; set; }
        public string? TCancelledCheque { get; set; }
        public bool BApprovalByAccounts { get; set; }
        public bool BIsPrimaryBankAccount { get; set; }

        public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
    }
}
