using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadTemplateMappingFiledResponseDto
    {
        public Guid PayHeadTemplateMappingId { get; set; }

        public Guid PayHeadId { get; set; }
        public Guid PayHeadTemplateId { get; set; }

        public IEnumerable<PayheadTemplateDetailListResponseDto> payheadTemplateDetailListResponseDtos { get; set; }

    }
}
