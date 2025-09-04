using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class OvertimeDailyDetailRequestModelDto
    {
        public Guid OvertimeDailyDetailID { get; set; }
        public decimal CalculatedOT { get; set; }
        public decimal RevisedCalculatedOT { get; set; }
        public DateTime? ApprovelDate { get; set; }
        public Guid EmployeeID { get; set; }
        public Guid BranchOTSettingID { get; set; }
        public Guid? CheckinMovementID { get; set; }
        public Guid? CheckOutMovementID { get; set; }
        public Guid? ApprovedByEmployeeID { get; set; }
        public DateTime? OverTimeDate { get; set; }
        public string RequestStatus { get; set; }
        public string OverTimeType { get; set; }
    }
}
