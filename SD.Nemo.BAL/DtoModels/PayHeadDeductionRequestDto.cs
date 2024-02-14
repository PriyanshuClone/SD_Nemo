using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadDeductionRequestDto
    {
        public Guid GuidPayHeadDeductionId { get; set; }
        public string TPayHeadDeductionName { get; set; }
        public string TPayHeadDeductionDisplayName { get; set; }
    }
}
