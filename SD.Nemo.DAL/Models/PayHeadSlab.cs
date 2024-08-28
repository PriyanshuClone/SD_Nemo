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
    public class PayHeadSlab
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadSlabId")]
        public Guid PayHeadSlabId { get; set; }
        public Guid PayHeadId { get; set; }

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }
        public string SlabCalculationType { get; set; } = null!;
        public string StartRange { get; set; } = null!;
        public string EndRange { get; set; } = null!;

        public string SlabValue { get; set; } = null!;
        public Guid PayHeadCalculationId { get; set; }

        [ForeignKey(nameof(PayHeadCalculationId))]
        public PayHeadCalculation PayHeadCalculation { get; set; }

    }
}
