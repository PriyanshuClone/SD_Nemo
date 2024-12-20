using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LeaveStatusRequestDto
    {
        public Guid EmployeeId { get; set; }
        public Guid RegularizationTypeId { get; set; }
        public Guid RegularizationRequestId { get; set; }
        public int ApproverStatus { get; set; }
        public DateTime DateofApprover { get; set; }
        //public int leaveRequestStatus { get; set; }
    }
}
