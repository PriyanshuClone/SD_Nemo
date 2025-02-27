using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class CompanyStatutoryIdentity : BaseClass
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CompanyStatutoryIdentityNoId")]
        public Guid Id { get; set; }
        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        [Required]
        public string CompanyPanNo { get; set; } = null!;
        public string? CompanyCinNo { get; set; }
        public string? CompanyPfNo { get; set; }
        public string? CompanyEsiNo { get; set; }
        public string? CompanyTanNo { get; set; }
        public string? CompanyTdsCircle { get; set; }
        public string? CompanyAoCode { get; set; }
        public string? PfCalculation { get; set; }
        public string? PfOverridableEmployee  { get; set; }

        public bool? isPfExpensesIncludeInCTC { get; set; }
        public bool?   isPfExpensesOverridableAtEmployeeLevel { get; set; }

        public string? TradeNumber { get; set; }

        public string? EIDNumber { get; set; }


        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual Company GuidCompanyBranch { get; set; } = null!;
    }
}
