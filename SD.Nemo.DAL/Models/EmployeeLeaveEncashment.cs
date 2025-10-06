using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeLeaveEncashment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeLeaveEncashmentId")]
        public Guid EmployeeLeaveEncashmentId { get; set; }

        public Guid? EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail? EmployeeBasicDetail { get; set; }

        public Guid? LeaveYearId { get; set; }
        [ForeignKey(nameof(LeaveYearId))]
        public virtual LeaveYear? LeaveYear { get; set; }


        public Guid? LeavetypeId { get; set; }
        [ForeignKey(nameof(LeavetypeId))]
        public virtual TblLeaveTypeMaster? LeaveType { get; set; }

        public string? ApplicationDate { get; set; }

        public int? NoOfDaysToEncash { get; set; }

        public string? Reason { get; set; }

        public decimal? Basic { get; set; }
        public decimal? DA { get; set; }
        public decimal? NetAmount { get; set; }

        public string? Status { get; set; } 

    }
}
