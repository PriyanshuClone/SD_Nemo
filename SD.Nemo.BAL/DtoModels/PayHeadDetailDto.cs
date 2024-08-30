using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadDetailDto
    {

        public Guid PayHeadDetailId { get; set; }
       
        public Guid PayHeadId { get; set; }

        public string CalculationType { get; set; } = null!;
        public string PayHeadValue { get; set; } = null!;

        public IEnumerable<PayHeadSlabDto> payHeadSlabDtos { get; set; }

        public IEnumerable<PayHeadCalculationDto> payHeadCalculationDtos { get; set; }

    }
}
