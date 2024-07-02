using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;
using SD.Nemo.DAL.Migrations;

namespace SD.Nemo.DAL.Models
{
    public class PayHeadTemplateMapping
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadTemplateMappingId")]
        public Guid PayHeadTemplateMappingId { get; set; }
        public string PayHeadCalculationBasedOnFixedOrPercent { get; set; } = null!;
        public string PayHeadValue { get; set; } = null!;
        public Guid PayHeadId { get; set; }

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }


        public Guid PayHeadTemplateId { get; set; }

        [ForeignKey(nameof(PayHeadTemplateId))]
        public PayHeadTemplate payHeadTemplate { get; set; }

        public virtual ICollection<PayHeadTemplateDetail> PayHeadTemplateDetails { get; set; }
        

    }
}
