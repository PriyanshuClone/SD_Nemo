using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class ProfessionalTax : BaseClass
    {
        //public ProfessionalTax()
        //{
        //    TblProfessionalTaxSlabs = new HashSet<ProfessionalTaxSlab>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ProfessionalTaxId")]
        public Guid Id { get; set; }
        //public Guid ProfessionalTaxId { get; set; }
        //public Guid? GuidProfessionalTaxSlabId { get; set; }
        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public virtual CompanyBranch CompanyBranch { get; set; }
        public string ProfessionalTaxState { get; set; } = null!;
        public string ProfessionalTaxDeductionCycle { get; set; } = null!;
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual CompanyBranch? GuidCompanyBranch { get; set; }
        //public virtual ProfessionalTaxSlab? GuidProfessionalTaxSlab { get; set; }
        //public virtual ICollection<ProfessionalTaxSlab> TblProfessionalTaxSlabs { get; set; }
    }
}
