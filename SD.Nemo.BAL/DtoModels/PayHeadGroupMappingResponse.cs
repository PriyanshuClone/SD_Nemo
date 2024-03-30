using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadGroupMappingResponse
    {
        public bool IsSuccessfulPayHeadGroupMapping { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}
