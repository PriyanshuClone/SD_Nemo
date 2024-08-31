using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadSlabMappingDto
    {
        public Guid PayHeadSlabMappingId { get; set; }

        public Guid PayHeadSlabId { get; set; }
        public Guid? PayHeadId { get; set; }
    }
}
