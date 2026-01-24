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
    public class PayHeadTemplateCommanResponseDto
    {
       
        public Guid PayHeadTemplateId { get; set; }
        public string PayHeadTemplateName { get; set; } = null!;
        public string PayHeadTemplateDescription { get; set; }
        public int Status { get; set; }

        public Guid? CompanyBranchId { get; set; }
        public string? BranchName { get; set; }
      
        public List<PayHeadTemplateCommanResponseByGroupDto> PayHeadTemplateCommanResponseByGroupDtos { get; set; }


        ///// Payheadtemplate mapping..............x.......................x


        //public ICollection<PayHeadTemplateMappingFiledResponseDto> PayHeadTemplateMappingFiledResponseDtos { get; set; }


    }
}
