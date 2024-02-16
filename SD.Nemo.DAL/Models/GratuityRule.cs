using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class GratuityRule : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("GratuituRuleId")]
        public Guid Id { get; set; }
        //public Guid GratuituRuleId { get; set; }
        public decimal MaxGratuityAmount { get; set; }
        public int NoOfDaysToCalculate { get; set; }
        public int NoOfDaysInMonth { get; set; }
        public Guid PayHeadId { get; set; }

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }

        public string GratuityRuleName { get; set; }
        public int  EligibilityLimitInYears { get; set; }
        public int Status { get; set; }
    }
}
