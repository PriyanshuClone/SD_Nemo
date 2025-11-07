using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class TDSStandardDeduction :BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("TDSStandardDeductionID")]
        public Guid TDSStandardDeductionID { get; set; }
        public decimal? StandardDeductionAmount { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public int? Status { get; set; }


    }
}
