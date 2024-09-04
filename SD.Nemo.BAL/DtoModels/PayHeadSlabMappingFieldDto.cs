using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadSlabMappingFieldDto
    {
        public Guid PayHeadSlabMappingId { get; set; }

        public Guid PayHeadSlabId { get; set; }
        public Guid? PayHeadId { get; set; }

        public PayHead PayHead { get; set; }


    }
}
