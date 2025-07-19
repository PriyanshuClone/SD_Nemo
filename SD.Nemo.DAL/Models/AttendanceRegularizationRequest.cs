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
    public class AttendanceRegularizationRequest : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid RegularizationRequestId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail EmployeeBasicDetails { get; set; }

        public Guid RegularizationTypeId { get; set; }
        [ForeignKey(nameof(RegularizationTypeId))]
        public virtual RegularizationTypeMaster RegularizationTypeMasters { get; set; }

        public string RegularizationTypeName { get; set; }
        public DateTime DateOfRegularization { get; set; }
        public string CheckType { get; set; }
        public DateTime Time { get; set; }
        public string ReasonForRegularization { get; set; }

        public int TotalDays { get; set; }

        public string RequestStatus { get; set; }

        public Guid LeavetypeId { get; set; }
        [ForeignKey(nameof(LeavetypeId))]
        public virtual TblLeaveTypeMaster LeaveTypeMaster { get; set; }

        public Guid LeaveSettingMasterId { get; set; }
        [ForeignKey(nameof(LeaveSettingMasterId))]
        public virtual TblLeaveSettingMaster LeaveSettingMaster { get; set; }

    }
}
