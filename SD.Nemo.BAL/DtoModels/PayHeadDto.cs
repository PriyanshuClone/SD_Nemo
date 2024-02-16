using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadDto
    {
        public Guid PayHeadId { get; set; }
        public string PayHeadName { get; set; } = null!;
        public string? PayHeadDisplayName { get; set; }
        public string PayHeadFrequency { get; set; } = null!;
        public string PayHeadCalculationBasedOnFixedOrPercent { get; set; } = null!;
        public decimal? PayHeadPercent { get; set; }
        public Guid? GuidPayHeadIdToCalculatePercentOn { get; set; }
        public bool? CalculatePercentOnCtc { get; set; }
        public decimal? PayHeadAmount { get; set; }
        public string PayHeadType { get; set; } = null!;
        public int Status { get; set; }

    }
}
