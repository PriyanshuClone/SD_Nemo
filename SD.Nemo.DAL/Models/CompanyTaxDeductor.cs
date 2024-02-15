using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class CompanyTaxDeductor : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CompanyTaxDeductorId")]
        public Guid Id { get; set; }
        public string TaxDeductorName { get; set; } = null!;
        public string TaxDeductorFatherName { get; set; } = null!;
        public string? TaxDeductorDesignation { get; set; }
        public string? TaxDeductorMobileNo { get; set; }
        public string? TaxDeductorEmailId { get; set; }
        //public Guid? GuidDeductorEmployeeId { get; set; }
        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual CompanyBranch? GuidCompanyBranch { get; set; }
        //public virtual EmployeeBasicDetail? GuidDeductorEmployee { get; set; }
    }
}
