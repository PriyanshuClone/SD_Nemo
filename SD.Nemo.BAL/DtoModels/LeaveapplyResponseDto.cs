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

        public Guid EmployeeId { get; set; }

        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeLastName { get; set; }

        public string? EmployeeCode { get; set; }
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int TotalDays { get; set; }
        public string RequestStatus { get; set; }

        public int LeaveTypeId { get; set; }
        public string LeaveTypeName { get; set; }

        public LeavesType LeavesType { get; set; }


    }
}
