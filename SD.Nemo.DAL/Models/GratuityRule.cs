using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class GratuityRule : BaseClass
    {
        public Guid GratuituRuleId { get; set; }
        public decimal maxGratuityAmount { get; set; }
        public int noOfDaysToCalculate { get; set; }
        public int noOfDaysInMonth { get; set; }
        public Guid PayHeadId { get; set; }
        public string GratuityRuleName { get; set; }
        public int  EligibilityLimitInYears { get; set; }
        public int NStatus { get; set; }
    }
}
