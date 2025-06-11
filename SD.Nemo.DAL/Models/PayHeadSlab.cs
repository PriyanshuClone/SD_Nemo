using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class PayHeadSlab : BaseClass
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadSlabId")]
        public Guid PayHeadSlabId { get; set; }
        public string SlabCalculationType { get; set; } = null!;
        public string StartRange { get; set; } = null!;
        public string EndRange { get; set; } = null!;
        public string PayHeadSlabName { get; set; } = null!;
        public string PayHeadSlabDisplayName { get; set; } = null!;

        public string SlabValue { get; set; } = null!;

        public Guid PayHeadDetailId { get; set; }

        [ForeignKey(nameof(PayHeadDetailId))]
        public PayHeadDetail PayHeadDetail { get; set; }

        public virtual ICollection<PayHeadSlabMapping> PayHeadSlabMappings { get; set; }



    }
}
