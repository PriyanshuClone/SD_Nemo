using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadDeductionDto
    {

        public Guid Id { get; set; }
        public string PayHeadDeductionName { get; set; } = null!;
        public string? PayHeadDeductionDisplayName { get; set; }

    }
}
