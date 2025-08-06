using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ArrearMasterDto
    {
        public Guid ArrearMasterId { get; set; }

        public string? ArrearMasterName { get; set; }
        public string? Discription { get; set; }
        public int Status { get; set; }
    }
}
