using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class TDSSlabsSettingDto
    {
        public Guid TDSSlabsSettingID { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public decimal? Rate { get; set; }
        public int? Status { get; set; }

        public Guid TDSStandardDeductionID { get; set; }
    }
}
