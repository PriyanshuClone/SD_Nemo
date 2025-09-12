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
    public class ShiftAllocation : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ShiftAllocationID")]
        public Guid ShiftAllocationID { get; set; }

        public DateTime EffectiveDate { get; set; }

        public Guid? EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid? ShiftID { get; set; }
        [ForeignKey(nameof(ShiftID))]
        public Shift Shift { get; set; }
        public int Status { get; set; }

    }
}
