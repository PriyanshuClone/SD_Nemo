using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadTemplateDetailDto
    {
        public Guid Id { get; set; }
        public Guid PayHeadTemplateId { get; set; }
        public Guid PayHeadId { get; set; }
        public int Status { get; set; }


    }
}
