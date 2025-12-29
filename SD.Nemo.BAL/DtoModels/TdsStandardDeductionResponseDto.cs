using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class TdsStandardDeductionResponseDto
    {
        public Guid TDSStandardDeductionID { get; set; }
        public decimal? StandardDeductionAmount { get; set; }
        public DateTime? EffectiveDate { get; set; }

        public List<TDSSlabsSettingDto> Slabs { get; set; }
    }
}
