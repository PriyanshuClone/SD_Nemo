using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadTemplateCommanResponseByGroupDto
    {

         public string PayHeadGroupName { get; set; } = null!; // Group by PayHeadGroupName
        public List<PayHeadTemplateMappingFiledResponseDto> PayHeadTemplateMappingFiledResponseDtos { get; set; }

    }
}
