using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.Design;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeBankDetail : BaseClass
    {
        [Key]
        
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeBankDetailId")]
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public Guid? BankMasterId { get; set; }

        [ForeignKey(nameof(BankMasterId))]
        public BankMaster? BankMaster { get; set; }
        [Required]
        public string AccountNumber { get; set; }
        public string Ifsccode { get; set; } = null!;
        public string? MicrCode { get; set; }
        public string AccountHolderName { get; set; } = null!;
        public string? BranchName { get; set; } 
        public string? BranchAddress { get; set; }
        public string? Bank { get; set; }
        public string AccountType { get; set; } = null!;
        public string? IBANNumber { get; set; }

        public string Status { get; set; } = null!;
        public string? PaymentType { get; set; }
        public string? CancelledCheque { get; set; }
        //public bool BApprovalByAccounts { get; set; }
        //public bool BIsPrimaryBankAccount { get; set; }

        //public virtual TblEmployeeBasicDetail GuidEmployee { get; set; } = null!;
    }
}
