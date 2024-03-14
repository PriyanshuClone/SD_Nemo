using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LocationTypeDto
    {
        public Guid Id { get; set; }
        //public Guid LocationTypeId { get; set; }
        public string LocationTypeName { get; set; } = null!;

        public int Status { get; set; }
    }
}
