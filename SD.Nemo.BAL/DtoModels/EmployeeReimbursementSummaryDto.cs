using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeReimbursementSummaryDto
    {
        public string Employee { get; set; }
        public string Department { get; set; }
        public string Type { get; set; }
        public int TotalApplications { get; set; }
        public int ApprovedCount { get; set; }
        public int PendingCount { get; set; }
        public int RejectedCount { get; set; }
        public decimal TotalApprovedAmount { get; set; }
        public decimal TotalPendingAmount { get; set; }
    }
}
