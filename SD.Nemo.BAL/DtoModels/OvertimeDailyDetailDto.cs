using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class OvertimeDailyDetailDto
    {
        public Guid OvertimeDailyDetailID { get; set; }

        public decimal CalculatedOT { get; set; }
        public string ApprovelDate { get; set; }
        public Guid EmployeeID { get; set; }
        public Guid BranchOTSettingID { get; set; }
        public Guid MovementID { get; set; }
        public Guid ApprovedByEmployeeID { get; set; }
        public string RequestStatus { get; set; }

    }
}
