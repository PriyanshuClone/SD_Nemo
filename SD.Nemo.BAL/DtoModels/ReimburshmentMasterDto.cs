using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ReimburshmentMasterDto
    {
        public Guid ReimburshmentMasterId { get; set; }

        public string? ReimburshmentType { get; set; }

        public string? Description { get; set; }

        public int? Status { get; set; }
    }
}
