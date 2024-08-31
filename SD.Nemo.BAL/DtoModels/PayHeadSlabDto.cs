using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadSlabDto
    {
        public Guid PayHeadSlabId { get; set; }
        public string? SlabCalculationType { get; set; } = null!;
        public string? StartRange { get; set; } = null!;
        public string? EndRange { get; set; } = null!;
        public string? PayHeadSlabName { get; set; } = null!;
        public string? PayHeadSlabDisplayName { get; set; } = null!;

        public string? SlabValue { get; set; } = null!;

        public Guid? PayHeadDetailId { get; set; }

        public IEnumerable<PayHeadSlabMappingDto> PayHeadSlabMappingDtos { get; set; }





    }
}
