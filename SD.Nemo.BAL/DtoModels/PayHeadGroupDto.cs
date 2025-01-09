using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadGroupDto
    {

        public Guid PayHeadGroupId { get; set; }

        public string PayHeadGroupName { get; set; }
        public int? SerialNumber { get; set; }

        public Decimal RoundedOff { get; set; }

        public string EffectiveDate { get; set; }
        public int Status { get; set; }
        public ICollection<PayHeadGroupCommanFieldResponseDto> PayHeadGroupCommanFieldResponses { get; set; }



    }
}
