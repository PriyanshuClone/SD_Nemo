using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LocationDto
    {
        public Guid Id { get; set; }
 
        public Guid? ParentLocationId { get; set; } = null;
        public string LocationName { get; set; } = null!;
        public string? PinCode { get; set; }
        public int LocationTypeId { get; set; }




        public int Status { get; set; }
    }
}
