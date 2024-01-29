using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class ProfessionalTax
    {
        public ProfessionalTax()
        {
            TblProfessionalTaxSlabs = new HashSet<ProfessionalTaxSlab>();
        }

        [Key]
        public Guid GuidProfessionalTaxId { get; set; }
        public Guid? GuidProfessionalTaxSlabId { get; set; }
        public Guid? GuidCompanyBranchId { get; set; }
        public string TProfessionalTaxState { get; set; } = null!;
        public string TProfessionalTaxDeductionCycle { get; set; } = null!;
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual CompanyBranch? GuidCompanyBranch { get; set; }
        public virtual ProfessionalTaxSlab? GuidProfessionalTaxSlab { get; set; }
        public virtual ICollection<ProfessionalTaxSlab> TblProfessionalTaxSlabs { get; set; }
    }
}
