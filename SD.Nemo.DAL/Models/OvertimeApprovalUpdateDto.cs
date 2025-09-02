using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class OvertimeApprovalUpdateDto
    {
        public Guid EmployeeID { get; set; }
        public Guid OvertimeDailyDetailID { get; set; }
        public string RequestStatus { get; set; }
        public Guid ApprovedByEmployeeID { get; set; }
    }
}
