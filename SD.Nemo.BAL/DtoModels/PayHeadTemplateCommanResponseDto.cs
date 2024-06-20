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

        /// Payheadtemplate mapping..............x.......................x

        ////PayheadTemplateDetail Dto........................x..........................x.............................x..........................x

        public IEnumerable<PayHeadTemplateMappingFiledResponseDto> PayHeadTemplateMappingFiledResponseDtos { get; set; }




    }
}
