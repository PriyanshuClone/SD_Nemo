using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadCalculationDto
    {
        public Guid PayHeadCalculationId { get; set; }
        public string CalculationType { get; set; } = null!;
        public string PayHeadValue { get; set; } = null!;
        public Guid? CustomFormulaId { get; set; }
        public Guid? PayHeadId { get; set; }
        public Guid PayHeadDetailId { get; set; }
        public int Status { get; set; }


    }
}
