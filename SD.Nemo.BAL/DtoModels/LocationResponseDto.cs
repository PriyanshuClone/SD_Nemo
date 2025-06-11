using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LocationResponseDto
    {
        public Guid Id { get; set; }

        public Guid? ParentLocationId { get; set; } = null;
        public string LocationName { get; set; } = null!;
        public int LocationTypeId { get; set; }
        public LocationType LocationType { get; set; }

        public int Status { get; set; }
    }
}
