using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblProfessionalTax
    {
        public TblProfessionalTax()
        {
            TblProfessionalTaxSlabs = new HashSet<TblProfessionalTaxSlab>();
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

        public virtual TblCompanyBranch? GuidCompanyBranch { get; set; }
        public virtual TblProfessionalTaxSlab? GuidProfessionalTaxSlab { get; set; }
        public virtual ICollection<TblProfessionalTaxSlab> TblProfessionalTaxSlabs { get; set; }
    }
}
