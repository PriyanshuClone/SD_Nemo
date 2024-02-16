using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class GratuityRuleDto
    {
        public Guid Id { get; set; }
        //public Guid GratuituRuleId { get; set; }
        public decimal MaxGratuityAmount { get; set; }
        public int NoOfDaysToCalculate { get; set; }
        public int NoOfDaysInMonth { get; set; }
        public Guid PayHeadId { get; set; }

        //[ForeignKey(nameof(PayHeadId))]
        //public PayHead PayHead { get; set; }

        public string GratuityRuleName { get; set; }
        public int EligibilityLimitInYears { get; set; }
        public int Status { get; set; }

    }
}
