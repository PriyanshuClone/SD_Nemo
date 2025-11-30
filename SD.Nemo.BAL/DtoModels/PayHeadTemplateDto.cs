using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadTemplateDto
    {
        public Guid PayHeadTemplateId { get; set; }
        public string PayHeadTemplateName { get; set; } = null!;
        public string PayHeadTemplateDescription { get; set; }
        public int Status { get; set; }
        public Guid? CompanyBranchId { get; set; }

        //public ICollection<PayHeadTemplateMappingFiledResponseDto> PayHeadTemplateMappingFiledResponseDtos { get; set; }



    }
}
