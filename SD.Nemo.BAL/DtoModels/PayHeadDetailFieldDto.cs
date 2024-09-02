using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadDetailFieldDto
    {
        public Guid PayHeadDetailId { get; set; }
        public string CalculationType { get; set; } = null!;
        public string PayHeadValue { get; set; } = null!;
        public Guid PayHeadId { get; set; }

        public ICollection<PayHeadSlabFieldDto> PayHeadSlabFieldDtos { get; set; }

        public ICollection<PayHeadCalculationFieldDto> PayHeadCalculationFieldDtos { get; set; }

    }
}
