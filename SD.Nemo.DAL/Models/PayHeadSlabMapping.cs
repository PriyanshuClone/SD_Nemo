using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace SD.Nemo.DAL.Models
{
    public class PayHeadSlabMapping : BaseClass
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadSlabMappingId")]
        public Guid PayHeadSlabMappingId { get; set; }

        public Guid PayHeadSlabId { get; set; }

        [ForeignKey(nameof(PayHeadSlabId))]
        public PayHeadSlab PayHeadSlab { get; set; }
        public Guid? PayHeadId { get; set; }

        // [ForeignKey(nameof(PayHeadId))]

        [JsonIgnore]
        public PayHead PayHead { get; set; }

    }
}
