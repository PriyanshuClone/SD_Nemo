using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadGroupCommanDto
    {
        public Guid PayHeadGroupId { get; set; }

        public string PayHeadGroupName { get; set; }

        public Decimal RoundedOff { get; set; }

        public string EffectiveDate { get; set; }
        public int Status { get; set; }


        //PayheadGroupMapping...............x........................x.........................x..........................x...............................x........................x

        public Guid PayHeadGroupMappingId { get; set; }
        //public Guid PayHeadGroupId { get; set; }

        public Guid CompanyBranchId { get; set; }
       
    }
}
