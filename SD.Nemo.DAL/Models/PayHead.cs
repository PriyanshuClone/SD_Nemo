using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{

    [Index(nameof(PayHeadName), IsUnique = true)]
    public partial class PayHead : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadId")]
        public Guid PayHeadId { get; set; }
        public int? SerialNumber { get; set; }

        [Column("PayHeadName")]
        public string PayHeadName { get; set; } = null!;
        public string? PayHeadDisplayName { get; set; }
        public string PayHeadFrequency { get; set; } = null!;
        public string PayHeadType { get; set; } = null!;
        public string? EligibilityMaxSalaryLimit { get; set; }
        public string? EligibilityMinSalaryLimit { get; set; }
        public string? MinSalaryAmt { get; set; }
        public string? MaxSalaryAmt { get; set; }
        public string? PayHeadMaxAmount { get; set; }
        public string? IsIncludeInCTC { get; set; }
        public string? IsOverrideAtCompanyLevel { get; set; }
        public string PayHeadMaxSalaryAmountAsPerCompany { get; set; } = null!;

        public string? IsOverrideAtEmployeeLevel { get; set; }
        public string? PayHeadMaxSalaryAmountEmployee { get; set; }

        public string? IncludeInSalarySlip { get; set; }
        public string? DisbursementFrequency { get; set; }

        public int? MonthsToSpread { get; set; }
        public string? StartMonthOfDisbursement { get; set; }

        public Guid? CompanyBranchId { get; set; }
        [ForeignKey("CompanyBranchId")]
        public virtual CompanyBranch CompanyBranch { get; set; }

        public Guid PayHeadGroupId { get; set; }

        [ForeignKey(nameof(PayHeadGroupId))]
        public PayHeadGroup PayHeadGroup { get; set; }

        public int Status { get; set; }

        public virtual ICollection<PayHeadDetail> PayHeadDetails { get; set; }


    }
}
