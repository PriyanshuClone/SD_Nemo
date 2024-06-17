using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadTemplateCommonDto
    {
      public PayHeadTemplateDto payHeadTemplateDto { get; set; }
      public IEnumerable<PayHeadTemplateMappingDto> payHeadTemplateMapping { get; set; }

      //public IEnumerable<PayHeadTemplateDetailDto> payHeadTemplateDetailsDto { get; set; }

    }

   
}
