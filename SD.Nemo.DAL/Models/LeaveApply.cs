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
    public class LeaveApply
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid LeaveApplyId { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail EmployeeBasicDetails { get; set; }

        public DateTime Startdate { get; set; }= DateTime.Now;

        public DateTime Enddate { get; set; } = DateTime.UtcNow;

        public string RequestStatus { get; set; } = "Pending";

        public string Description { get; set; }


        public string? Source { get; set; }


        public Guid? LeaveSettingMasterId { get; set; }
        [ForeignKey(nameof(LeaveSettingMasterId))]
        public virtual TblLeaveSettingMaster? LeaveSettingMaster { get; set; }

        public Guid? LeavetypeId { get; set; }
        [ForeignKey(nameof(LeavetypeId))]
        public virtual TblLeaveTypeMaster? LeaveTypeMaster { get; set; }


        public Guid? EmployeeAttendanceId { get; set; }
        [ForeignKey(nameof(EmployeeAttendanceId))]
        public virtual EmployeeAttendance? EmployeeAttendance { get; set; }


    }
}
