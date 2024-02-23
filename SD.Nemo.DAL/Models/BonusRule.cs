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
    public class BonusRule
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BonusRuleId")]
        public Guid Id { get; set; }

        public decimal BonusRuleLimit { get; set; }
        public decimal BonusRate { get; set; }
        public Guid PayHeadId { get; set; }

        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }
        public int Status { get; set; }

    }
}
