using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class PayHeadTemplateMapping: BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadTemplateMappingId")]
        public Guid PayHeadTemplateMappingId { get; set; }
        public string? PayHeadCalculationBasedOnFixedOrPercent { get; set; }
        public string? PayHeadValue { get; set; } 
        public Guid PayHeadId { get; set; }

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }


        public Guid PayHeadTemplateId { get; set; }

        [ForeignKey(nameof(PayHeadTemplateId))]
        public PayHeadTemplate payHeadTemplate { get; set; }

        public virtual ICollection<PayHeadTemplateDetail> PayHeadTemplateDetails { get; set; }
        

    }
}
