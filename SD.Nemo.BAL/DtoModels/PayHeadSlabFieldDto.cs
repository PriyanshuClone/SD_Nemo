using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadSlabFieldDto
    {
        public Guid PayHeadSlabId { get; set; }
        public string? SlabCalculationType { get; set; } = null!;
        public string? StartRange { get; set; } = null!;
        public string? EndRange { get; set; } = null!;
        public string? PayHeadSlabName { get; set; } = null!;
        public string? PayHeadSlabDisplayName { get; set; } = null!;

        public string? SlabValue { get; set; } = null!;

        public Guid PayHeadDetailId { get; set; }

        public ICollection<PayHeadSlabMappingFieldDto> PayHeadSlabMappingFieldDtos { get; set; }

    }
}
