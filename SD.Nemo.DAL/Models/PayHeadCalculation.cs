using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;
using SD.Nemo.DAL.Repositories;

namespace SD.Nemo.DAL.Models
{
    public class PayHeadCalculation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadCalculationId")]
        public Guid PayHeadCalculationId { get; set; }
        public string PayHeadCalculationBasedOnFixedOrPercent { get; set; } = null!;
        public string PayHeadValue { get; set; } = null!;


        public Guid PayHeadId { get; set; }

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }

        public Guid PayHeadDetailId { get; set; }

        [ForeignKey(nameof(PayHeadDetailId))]
        public PayHeadDetail PayHeadDetail { get; set; }

        public Guid CustomFormulaId { get; set; }

        [ForeignKey(nameof(CustomFormulaId))]
        public CustomFormula CustomFormula { get; set; }

        public int Status { get; set; }
    }
}
