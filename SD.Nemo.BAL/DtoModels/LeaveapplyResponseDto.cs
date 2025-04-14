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

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int TotalDays { get; set; }
        public string RequestStatus { get; set; }

        public int LeaveTypeId { get; set; }
        public string LeaveTypeName { get; set; }
    }
}
