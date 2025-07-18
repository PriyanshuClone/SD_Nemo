using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LeaveapplyResponseDto
    {
        public Guid LeaveApplyId { get; set; }

      
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int TotalDays { get; set; }
        public string RequestStatus { get; set; }

        public string LeaveTypeName { get; set; }
        public Guid LeaveTypeId { get; set; }

        public virtual TblLeaveTypeMaster LeaveTypeMaster { get; set; }
        public Guid EmployeeId { get; set; }
        public virtual EmployeeBasicDetail EmployeeBasicDetails { get; set; }
    }
}
