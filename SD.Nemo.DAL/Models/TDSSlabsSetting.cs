using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class TDSSlabsSetting : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("TDSSlabsSettingID")]
        public Guid TDSSlabsSettingID { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public decimal? Rate { get; set; }
        public int? Status { get; set; }

        public Guid TDSStandardDeductionID { get; set; }

        [ForeignKey(nameof(TDSStandardDeductionID))]
        public TDSStandardDeduction TDSStandardDeduction { get; set; }

    }
}
