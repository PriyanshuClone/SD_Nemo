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
    public class ShiftChangeAndSwap : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ShiftChangeAndSwapId")]
        public Guid ShiftChangeAndSwapId { get; set; }

        public DateTime? ApprovelDate { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? ToDate { get; set; }


        public Guid? RequestEmployeeID { get; set; }
        [ForeignKey(nameof(RequestEmployeeID))]
        public EmployeeBasicDetail RequestEmployee { get; set; }

        public Guid? ReplacedEmployeeID { get; set; }
        [ForeignKey(nameof(ReplacedEmployeeID))]
        public EmployeeBasicDetail? ReplacedEmployee { get; set; }

        public Guid? CurrentShiftID { get; set; }
        [ForeignKey(nameof(CurrentShiftID))]
        public Shift CurrentShift { get; set; }

        public Guid? RequestShiftID { get; set; }
        [ForeignKey(nameof(RequestShiftID))]
        public Shift RequestShift { get; set; }

        public Guid? ApprovedByEmployeeID { get; set; }
        [ForeignKey(nameof(ApprovedByEmployeeID))]
        public EmployeeBasicDetail? ApprovedbyEmployee { get; set; }

        public string Requeststatus { get; set; }


    }
}
