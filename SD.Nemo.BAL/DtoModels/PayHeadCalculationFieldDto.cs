using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadCalculationFieldDto
    {
        public Guid PayHeadCalculationId { get; set; }

        public Guid PayHeadDetailId { get; set; }

        public Guid? PayHeadId { get; set; }
        public PayHead PayHead { get; set; }

       
        public int Status { get; set; }
    }
}
