using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class OvertimeDailyDetailModelDto
    {
        public Guid OvertimeDailyDetailID { get; set; }
        public DateTime? OverTimeDate { get; set; }
        public decimal CalculatedOT { get; set; }
        public decimal RevisedCalculatedOT { get; set; }
        public string RequestStatus { get; set; }
        public string OverTimeType { get; set; }
        public string ShiftName { get; set; }
        public Guid CheckInId { get; set; }
        public Guid CheckOutId { get; set; }

    }
}
