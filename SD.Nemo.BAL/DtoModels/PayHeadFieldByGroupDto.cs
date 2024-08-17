using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadFieldByGroupDto
    {
        public string PayHeadGroupName { get; set; }
        public List<PayHeadFieldResponseList> PayHeadFieldResponseLists { get; set; }
    }
}
