using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadTemplateDto
    {
        public Guid Id { get; set; }
        public string PayHeadTemplateName { get; set; } = null!;
        public int Status { get; set; }



    }
}
