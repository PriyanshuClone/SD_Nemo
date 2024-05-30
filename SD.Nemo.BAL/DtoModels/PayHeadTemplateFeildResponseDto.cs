using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadTemplateFeildResponseDto
    {
        public Guid PayHeadTemplateDetailsId { get; set; }
        public string PayHeadTemplateName { get; set; } = null!;
        public string PayHeadTemplateDescription { get; set; }
        public string PayHeadCalculationBasedOnFixedOrPercent { get; set; }
        public decimal PayHeadValue { get; set; }
        public int Status { get; set; }

        public Guid PayHeadTemplateId { get; set; }
        public PayHeadTemplate PayHeadTemplate { get; set; }
        //public Guid CustomFormulaId { get; set; }
        //public CustomFormula CustomFormula { get; set; }
        public Guid PayHeadId { get; set; }
        public PayHead PayHead { get; set; }
        public Guid PayHeadCalculationId { get; set; }
        public PayHeadCalculation PayHeadCalculation { get; set; }
        public Guid PayHeadTemplateMappingId { get; set; }
        public PayHeadTemplateMapping PayHeadTemplateMapping { get; set; }

    }
}
