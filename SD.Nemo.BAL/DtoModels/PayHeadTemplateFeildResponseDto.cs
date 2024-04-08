using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadTemplateFeildResponseDto
    {
        public Guid PayHeadTemplateDetailsId { get; set; }
        
        public Guid PayHeadId { get; set; }
        public string PayHeadTemplateName { get; set; } = null!;
        public string PayHeadTemplateDescription { get; set; }
        public string PayHeadCalculationBasedOnFixedOrPercent { get; set; }
        public decimal PayHeadValue { get; set; }
        public Guid CustomFormulaId { get; set; }

        public Guid PayHeadIdToCalculatePercentOn { get; set; }
        public int Status { get; set; }

        public Guid PayHeadTemplateId { get; set; }
        public PayHeadTemplate PayHeadTemplate { get; set; }
    }
}
