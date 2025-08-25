using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class OverTimeMonthlyDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("OverTimeMonthlyDetailID")]
        public Guid OverTimeMonthlyDetailID { get; set; }

        public string TotalOTHoursINnonth { get; set; }

        public Guid BranchOTSettingID { get; set; }

        [ForeignKey(nameof(BranchOTSettingID))]
        public virtual BranchOvertimeSetting BranchOvertimeSetting { get; set; }

        public decimal TotalOTHoursInMonth { get; set; }


    }
}
