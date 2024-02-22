using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class BonusRuleDto
    {
        public Guid Id { get; set; }

        public decimal BonusRuleLimit { get; set; }
        public decimal BonusRate { get; set; }
        public Guid PayHeadId { get; set; }

      
        public int Status { get; set; }
    }
}
