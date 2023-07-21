using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblProfessionalTaxSlab
    {
        [Key]
        public Guid GuidProfessionalTaxSlabId { get; set; }
        public Guid? GuidProfessionalTaxId { get; set; }
        public string TProfessionalTaxSlabFrequency { get; set; } = null!;
        public string TProfessioanlTaxGrossSalarySlab { get; set; } = null!;
        public string TProfessionalTaxBasisFixedOrPercent { get; set; } = null!;
        public decimal? DProfessionalTaxAmount { get; set; }
        public decimal? DProfessionalTaxPercent { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

    }
}
