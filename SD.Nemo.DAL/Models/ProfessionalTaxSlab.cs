using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class ProfessionalTaxSlab : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ProfessionalTaxSlabId")]
        public Guid Id { get; set; }
        //public Guid ProfessionalTaxSlabId { get; set; }
        public Guid ProfessionalTaxId { get; set; }

        [ForeignKey(nameof(ProfessionalTaxId))]
        public virtual ProfessionalTax ProfessionalTax { get; set; }
        public string ProfessionalTaxSlabFrequency { get; set; } = null!;
        public string ProfessioanlTaxGrossSalarySlab { get; set; } = null!;
        public string ProfessionalTaxBasisFixedOrPercent { get; set; } = null!;
        public decimal? ProfessionalTaxAmount { get; set; }
        public decimal? ProfessionalTaxPercent { get; set; }
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

    }
}
