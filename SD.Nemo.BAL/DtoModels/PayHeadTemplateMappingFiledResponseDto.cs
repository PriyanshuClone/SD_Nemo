using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadTemplateMappingFiledResponseDto
    {
       
        public Guid PayHeadTemplateMappingId { get; set; }
        public string PayHeadCalculationBasedOnFixedOrPercent { get; set; } = null!;
        public string PayHeadValue { get; set; } = null!;
        public Guid PayHeadId { get; set; }
        public PayHead PayHead { get; set; }

        public Guid PayHeadTemplateId { get; set; }

        public List<PayheadTemplateDetailListResponseDto> PayheadTemplateDetailListResponseDtos { get; set; }

        public ICollection<PayHeadDetailFieldDto> PayHeadDetailFieldDtos { get; set; }

        //public ICollection<PayheadTemplateDetailListResponseDto> payheadTemplateDetailListResponseDtos { get; set; }


    }
}
